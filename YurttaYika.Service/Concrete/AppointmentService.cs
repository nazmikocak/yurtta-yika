using AutoMapper;
using MailKit.Net.Smtp;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Generators;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class AppointmentService : IAppointmentService
    {
        private const int MissedAppointmentCount = 5;
        private static readonly TimeSpan LayoutLifetime = TimeSpan.FromMinutes(10);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly IMailClient _mailClient;
        private readonly IQrCodeGenerator _qrCodeGenerator;
        private readonly ILogger<AppointmentService> _logger;


        public AppointmentService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheProvider cache,
            IMailClient mailClient,
            IQrCodeGenerator qrCodeGenerator,
            ILogger<AppointmentService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _mailClient = mailClient;
            _qrCodeGenerator = qrCodeGenerator;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<BookingResponseDto> GetBookingAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                _logger.BookingRead(userId);
                return new BookingResponseDto { IsApproved = false, MissedAppointments = [], LaundryRooms = [] };
            }

            var now = DateTime.UtcNow;
            var membership = await _repository.DormitoryMembership.GetStudentAsync(userId, ct);
            var blockedUntil = membership?.BlockedUntil;
            var missed = blockedUntil is null
                ? null
                : await _repository.Appointment.GetAllByUserIdAsync(userId, false, AppointmentStatus.NoShow, 1, MissedAppointmentCount, ct);
            var laundryRooms = await _repository.LaundryRoom.GetAllByDormitoryIdAsync(dormitory.Id, DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now)), ct) ?? [];

            _logger.BookingRead(userId);
            return new BookingResponseDto
            {
                IsApproved = true,
                BlockedUntil = TurkeyTimeConverter.FromUtc(blockedUntil),
                MissedAppointments = _mapper.Map<List<AppointmentResponseDto>>(missed ?? []),
                LaundryRooms = _mapper.Map<List<LaundryRoomResponseDto>>(laundryRooms.Where(laundryRoom => laundryRoom.IsActive))
            };
        }


        /// <inheritdoc />
        public async Task<AvailabilityResponseDto> GetAvailabilityAsync(Guid userId, Guid laundryRoomId, AvailabilityFilterRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(laundryRoomId, ct);
            if (laundryRoom is not { IsActive: true } || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı veya şu an kapalı.", ErrorCodes.LaundryRoomNotFound);
            }

            var now = TurkeyTimeConverter.FromUtc(DateTime.UtcNow);
            var today = DateOnly.FromDateTime(now);
            var hours = await _repository.LaundryRoomHour.GetAllByLaundryRoomIdAsync(laundryRoomId, ct) ?? [];
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(laundryRoomId, today, ct) ?? [];
            var days = Enumerable.Range(0, laundryRoom.MaxDaysAhead + 1).Select(today.AddDays).Select(day =>
            {
                var closure = closures.Find(item => item.ClosedOn.Equals(day));
                return new AvailableDayResponseDto
                {
                    Date = day,
                    IsOpen = closure is null && hours.Exists(hour => hour.DayOfWeek.Equals(day.DayOfWeek)),
                    ClosureReason = closure?.Reason
                };
            }).ToList();

            var date = request.Date ?? days.Find(day => day.IsOpen)?.Date ?? today;
            var openingHours = hours.Find(hour => hour.DayOfWeek.Equals(date.DayOfWeek));
            if (openingHours is null || !days.Exists(day => day.Date.Equals(date) && day.IsOpen))
            {
                _logger.AvailabilityRead(laundryRoomId, userId);
                return new AvailabilityResponseDto { Date = date, Days = days, Slots = [] };
            }

            var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(laundryRoomId, ct) ?? [];
            machines.RemoveAll(machine => !machine.Status.Equals(MachineStatus.Available));
            var midnight = date.ToDateTime(TimeOnly.MinValue);
            var busy = await _repository.Appointment.GetAllBusyByLaundryRoomIdAsync(
                laundryRoomId, TurkeyTimeConverter.ToUtc(midnight), TurkeyTimeConverter.ToUtc(midnight.AddDays(1)), ct) ?? [];

            var washingSlots = SlotGenerator.Generate(date, openingHours.OpensAt, openingHours.ClosesAt, laundryRoom.WashDurationMinutes);
            var dryingSlots = SlotGenerator.Generate(date, openingHours.OpensAt, openingHours.ClosesAt, laundryRoom.DryDurationMinutes);
            var slots = new List<AvailableSlotResponseDto>();
            foreach (var slot in request.Operation is AppointmentOperation.Drying ? dryingSlots : washingSlots)
            {
                var washingSlot = request.Operation is AppointmentOperation.Drying ? null : slot;
                var dryingSlot = request.Operation switch
                {
                    AppointmentOperation.Drying => slot,
                    AppointmentOperation.WashingAndDrying => dryingSlots.Find(item => item.StartsAt >= slot.EndsAt),
                    _ => null
                };
                if (slot.StartsAt <= now || (request.Operation is AppointmentOperation.WashingAndDrying && dryingSlot is null))
                {
                    continue;
                }

                // A booking made before the durations changed can overlap two of the present times.
                var washingMachineIds = machines.Where(machine => washingSlot is not null && machine.Type.Equals(MachineType.Washing)
                        && !busy.Exists(item => item.MachineId.Equals(machine.Id)
                            && item.StartsAt < TurkeyTimeConverter.ToUtc(washingSlot.EndsAt) && item.EndsAt > TurkeyTimeConverter.ToUtc(washingSlot.StartsAt)))
                    .Select(machine => machine.Id).ToList();
                var dryingMachineIds = machines.Where(machine => dryingSlot is not null && machine.Type.Equals(MachineType.Drying)
                        && !busy.Exists(item => item.MachineId.Equals(machine.Id)
                            && item.StartsAt < TurkeyTimeConverter.ToUtc(dryingSlot.EndsAt) && item.EndsAt > TurkeyTimeConverter.ToUtc(dryingSlot.StartsAt)))
                    .Select(machine => machine.Id).ToList();

                slots.Add(new AvailableSlotResponseDto
                {
                    StartsAt = slot.StartsAt,
                    EndsAt = (dryingSlot ?? slot).EndsAt,
                    CancelUntil = slot.StartsAt.AddMinutes(-laundryRoom.CancelLimitMinutes),
                    CanCancel = slot.StartsAt.AddMinutes(-laundryRoom.CancelLimitMinutes) > now,
                    CheckInOpensAt = slot.StartsAt.AddMinutes(-laundryRoom.CheckInBeforeMinutes),
                    CheckInClosesAt = slot.StartsAt.AddMinutes(laundryRoom.CheckInAfterMinutes),
                    DryingStartsAt = dryingSlot?.StartsAt,
                    WashingMachineIds = washingMachineIds,
                    DryingMachineIds = dryingMachineIds
                });
            }

            _logger.AvailabilityRead(laundryRoomId, userId);
            return new AvailabilityResponseDto { Date = date, Days = days, Slots = slots };
        }


        /// <inheritdoc />
        public async Task<LayoutResponseDto> GetLayoutAsync(Guid userId, Guid laundryRoomId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(laundryRoomId, ct);
            if (laundryRoom is not { IsActive: true } || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı veya şu an kapalı.", ErrorCodes.LaundryRoomNotFound);
            }

            var cacheKey = $"laundry:layout:{laundryRoomId}";
            var layout = _cache.Get<LayoutResponseDto>(cacheKey);
            if (layout is not null)
            {
                _logger.LayoutRead(laundryRoomId, userId);
                return layout;
            }

            var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(laundryRoomId, ct) ?? [];
            var items = await _repository.LayoutItem.GetAllByLaundryRoomIdAsync(laundryRoomId, ct) ?? [];
            layout = new LayoutResponseDto
            {
                Id = laundryRoom.Id,
                Name = laundryRoom.Name,
                ColumnCount = laundryRoom.ColumnCount,
                RowCount = laundryRoom.RowCount,
                // The note is written for the staff.
                Machines = _mapper.Map<List<MachineResponseDto>>(machines).ConvertAll(machine => machine with { Note = null }),
                Items = _mapper.Map<List<LayoutItemResponseDto>>(items)
            };

            _cache.Set(cacheKey, layout, LayoutLifetime);
            _logger.LayoutRead(laundryRoomId, userId);
            return layout;
        }


        /// <inheritdoc />
        public async Task<CreatedAppointmentResponseDto> CreateAsync(Guid userId, CreateAppointmentRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }

            if (request.WashingMachineId is null && request.DryingMachineId is null)
            {
                throw new BadRequestException("Lütfen bir makine seçin.", ErrorCodes.MachineNotAvailable);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(request.LaundryRoomId!.Value, ct);
            if (laundryRoom is not { IsActive: true } || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı veya şu an kapalı.", ErrorCodes.LaundryRoomNotFound);
            }

            var now = TurkeyTimeConverter.FromUtc(DateTime.UtcNow);
            var today = DateOnly.FromDateTime(now);
            var date = request.Date!.Value;
            var startsAt = date.ToDateTime(request.StartsAt!.Value);
            var hours = await _repository.LaundryRoomHour.GetAllByLaundryRoomIdAsync(laundryRoom.Id, ct) ?? [];
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(laundryRoom.Id, today, ct) ?? [];
            var openingHours = closures.Exists(closure => closure.ClosedOn.Equals(date)) ? null : hours.Find(hour => hour.DayOfWeek.Equals(date.DayOfWeek));
            if (openingHours is null || startsAt <= now || date > today.AddDays(laundryRoom.MaxDaysAhead))
            {
                throw new ConflictException("Seçtiğiniz saat artık uygun değil. Lütfen başka bir saat seçin.", ErrorCodes.SlotNotBookable);
            }

            var washingSlot = request.WashingMachineId is null
                ? null
                : SlotGenerator.Generate(date, openingHours.OpensAt, openingHours.ClosesAt, laundryRoom.WashDurationMinutes)
                    .Find(slot => slot.StartsAt.Equals(startsAt));
            var dryingSlots = SlotGenerator.Generate(date, openingHours.OpensAt, openingHours.ClosesAt, laundryRoom.DryDurationMinutes);
            // Drying alone starts at the chosen time; after washing it takes the first time that follows.
            var dryingSlot = request.DryingMachineId is null
                ? null
                : dryingSlots.Find(slot => request.WashingMachineId is null ? slot.StartsAt.Equals(startsAt) : slot.StartsAt >= washingSlot?.EndsAt);
            if ((request.WashingMachineId is not null && washingSlot is null) || (request.DryingMachineId is not null && dryingSlot is null))
            {
                throw new ConflictException("Seçtiğiniz saat artık uygun değil. Lütfen başka bir saat seçin.", ErrorCodes.SlotNotBookable);
            }

            var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(laundryRoom.Id, ct) ?? [];
            var chosen = new List<(Guid MachineId, TimeSlot Slot)>();
            foreach (var (machineId, type, slot) in new[]
            {
                (request.WashingMachineId, MachineType.Washing, washingSlot),
                (request.DryingMachineId, MachineType.Drying, dryingSlot)
            })
            {
                if (machineId is null)
                {
                    continue;
                }

                if (!machines.Exists(machine => machine.Id.Equals(machineId.Value) && machine.Type.Equals(type)))
                {
                    throw new ConflictException("Seçtiğiniz makine artık kullanılamıyor. Lütfen başka bir makine seçin.", ErrorCodes.MachineNotAvailable);
                }

                chosen.Add((machineId.Value, slot!));
            }

            var appointmentIds = new List<Guid>();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                foreach (var (machineId, slot) in chosen)
                {
                    var appointment = await _repository.Appointment.CreateAsync(new Appointment
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        MachineId = machineId,
                        Status = AppointmentStatus.Booked,
                        LocalDate = date,
                        StartsAt = TurkeyTimeConverter.ToUtc(slot.StartsAt),
                        EndsAt = TurkeyTimeConverter.ToUtc(slot.EndsAt),
                        CancelUntil = TurkeyTimeConverter.ToUtc(slot.StartsAt.AddMinutes(-laundryRoom.CancelLimitMinutes)),
                        CheckInOpensAt = TurkeyTimeConverter.ToUtc(slot.StartsAt.AddMinutes(-laundryRoom.CheckInBeforeMinutes)),
                        CheckInClosesAt = TurkeyTimeConverter.ToUtc(slot.StartsAt.AddMinutes(laundryRoom.CheckInAfterMinutes)),
                        TicketKey = TokenHasher.CreateToken(),
                        TicketCode = TicketCodeGenerator.Generate()
                    }, _unitOfWork, ct);
                    appointmentIds.Add(appointment.Id);
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when ((ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_slot_free"))
                || (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_appointments_machine_id_starts_at_active")))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Seçtiğiniz saat az önce doldu. Lütfen başka bir saat seçin.", ErrorCodes.SlotTaken);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_daily_limit"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu gün için randevu hakkınız doldu. Lütfen başka bir gün seçin.", ErrorCodes.DailyLimitReached);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_machine_available"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Seçtiğiniz makine artık kullanılamıyor. Lütfen başka bir makine seçin.", ErrorCodes.MachineNotAvailable);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_blocked"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ForbiddenException("Gelmediğiniz randevular nedeniyle şu an randevu alamazsınız.", ErrorCodes.BookingBlocked);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_membership"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            var isEmailSent = true;
            foreach (var appointmentId in appointmentIds)
            {
                try
                {
                    var appointment = await _repository.Appointment.GetByIdAsync(appointmentId, CancellationToken.None);
                    await _mailClient.SendAppointmentBookedAsync(_mapper.Map<AppointmentResponseDto>(appointment), _qrCodeGenerator.CreatePng(appointment!.TicketKey));
                }
                catch (Exception ex)
                {
                    // The booking is already saved, and the ticket is also on the site.
                    _logger.AppointmentBookingEmailFailed(appointmentId, ex.GetType().Name, (int?)(ex as SmtpCommandException)?.StatusCode);
                    isEmailSent = false;
                    break;
                }
            }

            _logger.AppointmentsCreated(appointmentIds, userId);
            return new CreatedAppointmentResponseDto { Ids = appointmentIds, IsEmailSent = isEmailSent };
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<AppointmentResponseDto>> GetAllAsync(Guid userId, bool isUpcoming, AppointmentFilterRequestDto request, CancellationToken ct = default)
        {
            var appointments = await _repository.Appointment.GetAllByUserIdAsync(userId, isUpcoming, null, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.Appointment.GetCountByUserIdAsync(userId, isUpcoming, null, ct);

            _logger.AppointmentsRead(appointments.Count, userId);
            return new PaginationResponseDto<AppointmentResponseDto>
            {
                Items = _mapper.Map<List<AppointmentResponseDto>>(appointments),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<TicketResponseDto> GetTicketAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }

            var appointment = await _repository.Appointment.GetByIdAsync(id, ct);
            if (appointment is null || !appointment.UserId.Equals(userId) || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
            }

            _logger.TicketRead(id, userId);
            return new TicketResponseDto
            {
                Appointment = _mapper.Map<AppointmentResponseDto>(appointment),
                QrCode = Convert.ToBase64String(_qrCodeGenerator.CreatePng(appointment.TicketKey))
            };
        }


        /// <inheritdoc />
        public async Task<BookingCompletedResponseDto> GetCompletedAsync(Guid userId, Guid id, Guid? secondId, bool isEmailSent, CancellationToken ct = default)
        {
            var tickets = new List<TicketResponseDto> { await GetTicketAsync(userId, id, ct) };
            if (secondId is not null)
            {
                tickets.Add(await GetTicketAsync(userId, secondId.Value, ct));
            }

            _logger.BookingCompletedRead(id, userId);
            return new BookingCompletedResponseDto { Tickets = tickets, IsEmailSent = isEmailSent };
        }


        /// <inheritdoc />
        public async Task CancelAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = user?.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new ForbiddenException("Randevu alabilmek için yurt başvurunuzun onaylanması gerekir.", ErrorCodes.NotApprovedStudent);
            }

            var appointment = await _repository.Appointment.GetByIdAsync(id, ct);
            if (appointment is null || !appointment.UserId.Equals(userId) || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
            }

            appointment.CancelledById = userId;
            appointment.CancellationReason = CancellationReason.ByStudent;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.Appointment.CancelAsync(appointment, _unitOfWork, ct)
                    ?? throw new ConflictException("Bu randevu daha önce iptal edilmiş veya sona ermiş.", ErrorCodes.AppointmentNotOpen);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_cancel_until"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu randevunun iptal süresi doldu.", ErrorCodes.CancelDeadlinePassed);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AppointmentCancelled(id, userId);

            try
            {
                await _mailClient.SendAppointmentCancelledAsync(_mapper.Map<AppointmentResponseDto>(appointment));
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("Randevunuz iptal edildi ancak bilgilendirme e-postası gönderilemedi.", ErrorCodes.EmailNotSent, ex);
            }
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<AppointmentResponseDto>> GetAllByDormitoryAsync(Guid userId, DormitoryAppointmentFilterRequestDto request, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            (DateOnly? dateFrom, DateOnly? dateTo) = request.Period switch
            {
                AppointmentPeriod.Today => (today, today),
                AppointmentPeriod.Tomorrow => (today.AddDays(1), today.AddDays(1)),
                AppointmentPeriod.ThisWeek => (monday, monday.AddDays(6)),
                _ => ((DateOnly?)null, (DateOnly?)null)
            };
            var search = request.Search?.Trim();
            var appointments = await _repository.Appointment.GetAllByDormitoryIdAsync(
                dormitory.Id, search, request.LaundryRoomId, dateFrom, dateTo, request.Status,
                request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.Appointment.GetCountByDormitoryIdAsync(dormitory.Id, search, request.LaundryRoomId, dateFrom, dateTo, request.Status, ct);

            _logger.DormitoryAppointmentsRead(appointments.Count, dormitory.Id, userId);
            return new PaginationResponseDto<AppointmentResponseDto>
            {
                Items = _mapper.Map<List<AppointmentResponseDto>>(appointments),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<AppointmentResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var appointment = await _repository.Appointment.GetByIdAsync(id, ct);
            if (appointment is null || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
            }

            _logger.AppointmentRead(id, userId);
            return _mapper.Map<AppointmentResponseDto>(appointment);
        }


        /// <inheritdoc />
        public async Task<CheckTicketResponseDto> CheckTicketAsync(Guid userId, CheckTicketRequestDto request, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            // A QR code holds the long key, and a person types the short code, with or without its space.
            var ticket = request.Ticket.Replace(" ", string.Empty);
            var appointment = ticket.Length.Equals(TicketCodeGenerator.Length)
                ? await _repository.Appointment.GetByTicketCodeAsync(ticket.ToUpperInvariant(), ct)
                : await _repository.Appointment.GetByTicketKeyAsync(ticket, ct);
            if (appointment is null || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Yurdunuza ait böyle bir bilet bulunamadı. Kodu kontrol edin.", ErrorCodes.TicketNotFound);
            }

            _logger.TicketChecked(appointment.Id, userId);
            return new CheckTicketResponseDto
            {
                State = appointment.Status switch
                {
                    AppointmentStatus.Cancelled => TicketState.Cancelled,
                    AppointmentStatus.CheckedIn or AppointmentStatus.Completed => TicketState.AlreadyCheckedIn,
                    AppointmentStatus.NoShow => TicketState.Expired,
                    _ => appointment.CheckInOpensAt > DateTime.UtcNow ? TicketState.TooEarly : TicketState.Valid
                },
                Appointment = _mapper.Map<AppointmentResponseDto>(appointment)
            };
        }


        /// <inheritdoc />
        public async Task<AppointmentResponseDto> CheckInAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var appointment = await _repository.Appointment.GetByIdAsync(id, ct);
            if (appointment is null || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
            }

            appointment.CheckedInById = userId;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                var checkedIn = await _repository.Appointment.CheckInAsync(appointment, _unitOfWork, ct)
                    ?? throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
                appointment.Status = checkedIn.Status;
                appointment.CheckedInAt = checkedIn.CheckedInAt;

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_not_cancelled"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu randevu iptal edilmiş.", ErrorCodes.TicketCancelled);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_checked_in_once"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu bilet daha önce okutulmuş.", ErrorCodes.TicketAlreadyUsed);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_check_in_opens_at"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu biletin giriş saati henüz gelmedi.", ErrorCodes.CheckInNotOpen);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_appointments_check_in_closes_at"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu biletin giriş süresi doldu.", ErrorCodes.CheckInClosed);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AppointmentCheckedIn(id, appointment.UserId, userId);
            return _mapper.Map<AppointmentResponseDto>(appointment);
        }


        /// <inheritdoc />
        public async Task CancelByDormitoryAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var appointment = await _repository.Appointment.GetByIdAsync(id, ct);
            if (appointment is null || !appointment.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Randevu bulunamadı.", ErrorCodes.AppointmentNotFound);
            }

            appointment.Status = AppointmentStatus.Cancelled;
            appointment.CancelledById = userId;
            appointment.CancellationReason = CancellationReason.ByManager;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                var cancelled = await _repository.Appointment.BulkUpdateAsync([appointment], _unitOfWork, ct);
                if (cancelled.Count.Equals(0))
                {
                    throw new ConflictException("Bu randevu daha önce iptal edilmiş, kullanılmış veya sona ermiş.", ErrorCodes.AppointmentNotOpen);
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AppointmentCancelledByDormitory(id, appointment.UserId, userId);

            var unsentCount = await _mailClient.SendAppointmentsCancelledAsync([_mapper.Map<AppointmentResponseDto>(appointment)], CancellationReason.ByManager);
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Randevu iptal edildi ancak öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }
    }
}
