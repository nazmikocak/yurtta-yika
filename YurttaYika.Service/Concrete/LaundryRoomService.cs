using AutoMapper;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class LaundryRoomService : ILaundryRoomService
    {
        private static readonly TimeOnly DefaultOpensAt = new(9, 0);
        private static readonly TimeOnly DefaultClosesAt = new(22, 0);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly IMailClient _mailClient;


        public LaundryRoomService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper, ICacheProvider cache, IMailClient mailClient)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _mailClient = mailClient;
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoomResponseDto>> GetAllAsync(Guid userId, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var laundryRooms = await _repository.LaundryRoom.GetAllByDormitoryIdAsync(dormitory.Id, today, ct) ?? [];
            return _mapper.Map<List<LaundryRoomResponseDto>>(laundryRooms);
        }


        /// <inheritdoc />
        public async Task CreateAsync(Guid userId, CreateLaundryRoomRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var hours = Enum.GetValues<DayOfWeek>()
                .Select(day => new LaundryRoomHour { DayOfWeek = day, OpensAt = DefaultOpensAt, ClosesAt = DefaultClosesAt })
                .ToList();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                var laundryRoom = await _repository.LaundryRoom.CreateAsync(new LaundryRoom
                {
                    DormitoryId = dormitory.Id,
                    Name = request.Name.Trim(),
                    ColumnCount = (byte)request.ColumnCount!.Value,
                    RowCount = (byte)request.RowCount!.Value
                }, _unitOfWork, ct);
                await _repository.LaundryRoomHour.ReplaceAsync(laundryRoom.Id, dormitory.Id, hours, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_laundry_rooms_dormitory_id_name"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu adla kayıtlı bir çamaşırhane var. Lütfen başka bir ad girin.", ErrorCodes.LaundryRoomNameInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }


        /// <inheritdoc />
        public async Task UpdateAsync(Guid userId, Guid id, UpdateLaundryRoomRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var columnCount = (byte)request.ColumnCount!.Value;
            var rowCount = (byte)request.RowCount!.Value;
            if (columnCount < laundryRoom.ColumnCount || rowCount < laundryRoom.RowCount)
            {
                var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
                var items = await _repository.LayoutItem.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
                if (machines.Exists(machine => machine.ColumnIndex >= columnCount || machine.RowIndex >= rowCount)
                    || items.Exists(item => item.ColumnIndex >= columnCount || item.RowIndex >= rowCount
                        || item.WallIndex >= (item.Wall is LayoutWall.Top or LayoutWall.Bottom ? columnCount : rowCount)))
                {
                    throw new ConflictException("Küçültülen alanda makine veya başka bir öge var. Önce yerleşim düzeninden taşıyın.", ErrorCodes.LayoutOutOfBounds);
                }
            }

            var now = DateTime.UtcNow;
            var affected = laundryRoom.IsActive && !request.IsActive
                ? await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, id, null, null, null, now, ct) ?? []
                : [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            laundryRoom.Name = request.Name.Trim();
            laundryRoom.IsActive = request.IsActive;
            laundryRoom.ColumnCount = columnCount;
            laundryRoom.RowCount = rowCount;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.LaundryRoom.UpdateAsync(laundryRoom, _unitOfWork, ct);
                if (affected.Count > 0)
                {
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.RoomClosed, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_laundry_rooms_dormitory_id_name"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu adla kayıtlı bir çamaşırhane var. Lütfen başka bir ad girin.", ErrorCodes.LaundryRoomNameInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"laundry:layout:{id}");

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.RoomClosed)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var now = DateTime.UtcNow;
            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, id, null, null, null, now, ct) ?? [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (affected.Count > 0)
                {
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.RoomClosed, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _repository.LaundryRoom.DeleteAsync(laundryRoom.Id, dormitory.Id, now, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_laundry_rooms_has_appointments"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Çamaşırhanede süren bir randevu var. Randevu bitince yeniden deneyin.", ErrorCodes.LaundryRoomInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"laundry:layout:{id}");

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.RoomClosed)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task<LaundryRoomRulesResponseDto> GetRulesAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var hours = await _repository.LaundryRoomHour.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
            // The membership carries only the name of the dormitory, not its rules.
            var dormitoryRules = await _repository.Dormitory.GetByIdAsync(dormitory.Id, ct)
                ?? throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            var weekday = hours.Find(hour => hour.DayOfWeek.Equals(DayOfWeek.Monday));
            var saturday = hours.Find(hour => hour.DayOfWeek.Equals(DayOfWeek.Saturday));
            var sunday = hours.Find(hour => hour.DayOfWeek.Equals(DayOfWeek.Sunday));

            return new LaundryRoomRulesResponseDto
            {
                Id = laundryRoom.Id,
                Name = laundryRoom.Name,
                IsWeekdayOpen = weekday is not null,
                WeekdayOpensAt = weekday?.OpensAt ?? DefaultOpensAt,
                WeekdayClosesAt = weekday?.ClosesAt ?? DefaultClosesAt,
                IsSaturdayOpen = saturday is not null,
                SaturdayOpensAt = saturday?.OpensAt ?? DefaultOpensAt,
                SaturdayClosesAt = saturday?.ClosesAt ?? DefaultClosesAt,
                IsSundayOpen = sunday is not null,
                SundayOpensAt = sunday?.OpensAt ?? DefaultOpensAt,
                SundayClosesAt = sunday?.ClosesAt ?? DefaultClosesAt,
                WashDurationMinutes = laundryRoom.WashDurationMinutes,
                DryDurationMinutes = laundryRoom.DryDurationMinutes,
                MaxDaysAhead = laundryRoom.MaxDaysAhead,
                DailyLimit = laundryRoom.DailyLimit,
                CancelLimitMinutes = laundryRoom.CancelLimitMinutes,
                CheckInBeforeMinutes = laundryRoom.CheckInBeforeMinutes,
                CheckInAfterMinutes = laundryRoom.CheckInAfterMinutes,
                NoShowLimit = dormitoryRules.NoShowLimit,
                BlockDays = dormitoryRules.BlockDays
            };
        }


        /// <inheritdoc />
        public async Task UpdateRulesAsync(Guid userId, Guid id, UpdateLaundryRoomRulesRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var hours = new List<LaundryRoomHour>();
            foreach (var day in Enum.GetValues<DayOfWeek>())
            {
                var (isOpen, opensAt, closesAt) = day switch
                {
                    DayOfWeek.Saturday => (request.IsSaturdayOpen, request.SaturdayOpensAt, request.SaturdayClosesAt),
                    DayOfWeek.Sunday => (request.IsSundayOpen, request.SundayOpensAt, request.SundayClosesAt),
                    _ => (request.IsWeekdayOpen, request.WeekdayOpensAt, request.WeekdayClosesAt)
                };
                if (!isOpen)
                {
                    continue;
                }

                if (opensAt is null || closesAt is null || closesAt <= opensAt)
                {
                    throw new BadRequestException("Açık günlerin saatlerini girin. Kapanış, açılıştan sonra olmalıdır.", ErrorCodes.InvalidHours);
                }

                hours.Add(new LaundryRoomHour { DayOfWeek = day, OpensAt = opensAt.Value, ClosesAt = closesAt.Value });
            }

            if (request.CheckInAfterMinutes > Math.Min(request.WashDurationMinutes!.Value, request.DryDurationMinutes!.Value))
            {
                throw new BadRequestException("Geç giriş süresi, yıkama ve kurutma süresinden uzun olamaz.", ErrorCodes.InvalidCheckInWindow);
            }

            // Booked times keep their length; only the ones outside the new opening hours are lost.
            var now = DateTime.UtcNow;
            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, id, null, null, null, now, ct) ?? [];
            affected.RemoveAll(appointment =>
            {
                var startsAt = TurkeyTimeConverter.FromUtc(appointment.StartsAt);
                var endsAt = TurkeyTimeConverter.FromUtc(appointment.EndsAt);
                return hours.Exists(hour => hour.DayOfWeek.Equals(startsAt.DayOfWeek)
                    && startsAt >= startsAt.Date.Add(hour.OpensAt.ToTimeSpan())
                    && endsAt <= startsAt.Date.Add(hour.ClosesAt.ToTimeSpan()));
            });
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            laundryRoom.WashDurationMinutes = (short)request.WashDurationMinutes!.Value;
            laundryRoom.DryDurationMinutes = (short)request.DryDurationMinutes!.Value;
            laundryRoom.MaxDaysAhead = (byte)request.MaxDaysAhead!.Value;
            laundryRoom.DailyLimit = (byte)request.DailyLimit!.Value;
            laundryRoom.CancelLimitMinutes = (short)request.CancelLimitMinutes!.Value;
            laundryRoom.CheckInBeforeMinutes = (short)request.CheckInBeforeMinutes!.Value;
            laundryRoom.CheckInAfterMinutes = (short)request.CheckInAfterMinutes!.Value;
            dormitory.NoShowLimit = (byte)request.NoShowLimit!.Value;
            dormitory.BlockDays = (byte)request.BlockDays!.Value;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.LaundryRoom.UpdateRulesAsync(laundryRoom, _unitOfWork, ct);
                await _repository.LaundryRoomHour.ReplaceAsync(id, dormitory.Id, hours, _unitOfWork, ct);
                await _repository.Dormitory.UpdateRulesAsync(dormitory, _unitOfWork, ct);
                if (affected.Count > 0)
                {
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.ScheduleChanged, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ScheduleChanged)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoomClosureResponseDto>> GetAllClosuresAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(laundryRoom.Id, dormitory.Id, today, ct) ?? [];
            return _mapper.Map<List<LaundryRoomClosureResponseDto>>(closures);
        }


        /// <inheritdoc />
        public async Task CreateClosureAsync(Guid userId, Guid id, CreateLaundryRoomClosureRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var now = DateTime.UtcNow;
            var closedOn = request.ClosedOn!.Value;
            if (closedOn < DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now)))
            {
                throw new BadRequestException("Geçmiş bir tarih kapatılamaz. Lütfen bugünü veya sonraki bir günü seçin.", ErrorCodes.ClosureInPast);
            }

            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, id, null, null, closedOn, now, ct) ?? [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.LaundryRoomClosure.CreateAsync(new LaundryRoomClosure
                {
                    LaundryRoomId = laundryRoom.Id,
                    ClosedOn = closedOn,
                    Reason = request.Reason.Trim()
                }, dormitory.Id, _unitOfWork, ct);
                if (affected.Count > 0)
                {
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.RoomClosed, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_laundry_room_closures_laundry_room_id_closed_on"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu tarih zaten kapalı.", ErrorCodes.ClosureDateInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.RoomClosed)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task DeleteClosureAsync(Guid userId, Guid id, Guid closureId, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(id, dormitory.Id, today, ct) ?? [];
            var closure = closures.Find(item => item.Id.Equals(closureId))
                ?? throw new NotFoundException("Kapalı gün bulunamadı.", ErrorCodes.ClosureNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.LaundryRoomClosure.DeleteAsync(closure.Id, dormitory.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }


        /// <inheritdoc />
        public async Task<LayoutResponseDto> GetLayoutAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
            var items = await _repository.LayoutItem.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
            return new LayoutResponseDto
            {
                Id = laundryRoom.Id,
                Name = laundryRoom.Name,
                ColumnCount = laundryRoom.ColumnCount,
                RowCount = laundryRoom.RowCount,
                Machines = _mapper.Map<List<MachineResponseDto>>(machines),
                Items = _mapper.Map<List<LayoutItemResponseDto>>(items)
            };
        }


        /// <inheritdoc />
        public async Task UpdateLayoutAsync(Guid userId, Guid id, UpdateLayoutRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);

            // A machine that is neither placed nor removed was added in another window; saving would hide it.
            var machines = await _repository.Machine.GetAllByLaundryRoomIdAsync(id, dormitory.Id, ct) ?? [];
            var sentIds = request.Machines.Where(machine => machine.Id is not null).Select(machine => machine.Id!.Value).Concat(request.RemovedMachineIds).ToList();
            if (!sentIds.Count.Equals(machines.Count) || !sentIds.ToHashSet().SetEquals(machines.Select(machine => machine.Id)))
            {
                throw new ConflictException("Yerleşim başka bir pencerede değiştirilmiş. Lütfen sayfayı yenileyip yeniden deneyin.", ErrorCodes.LayoutChanged);
            }

            var tables = request.Items.Where(item => item.Type.Equals(LayoutItemType.Table)).ToList();
            var openings = request.Items.Where(item => !item.Type.Equals(LayoutItemType.Table)).ToList();
            var cells = request.Machines.GroupBy(machine => (machine.ColumnIndex, machine.RowIndex)).ToList();
            var areMachinesValid = cells.TrueForAll(cell => cell.Key.ColumnIndex < laundryRoom.ColumnCount && cell.Key.RowIndex < laundryRoom.RowCount
                && cell.Select(machine => machine.StackLevel!.Value).Order().SequenceEqual(Enumerable.Range(0, cell.Count())));
            var areTablesValid = tables.TrueForAll(item => item.ColumnIndex < laundryRoom.ColumnCount && item.RowIndex < laundryRoom.RowCount
                    && item.Wall is null && item.WallIndex is null && !cells.Exists(cell => cell.Key.Equals((item.ColumnIndex, item.RowIndex))))
                && tables.DistinctBy(item => (item.ColumnIndex, item.RowIndex)).Count().Equals(tables.Count);
            var areOpeningsValid = openings.TrueForAll(item => item.Wall is not null && item.ColumnIndex is null && item.RowIndex is null
                    && item.WallIndex < (item.Wall is LayoutWall.Top or LayoutWall.Bottom ? laundryRoom.ColumnCount : laundryRoom.RowCount))
                && openings.DistinctBy(item => (item.Wall, item.WallIndex)).Count().Equals(openings.Count);
            if (!areMachinesValid || !areTablesValid || !areOpeningsValid)
            {
                throw new BadRequestException("Yerleşimde üst üste gelen veya alanın dışında kalan ögeler var.", ErrorCodes.InvalidLayout);
            }

            var now = DateTime.UtcNow;
            var affected = request.RemovedMachineIds.Count > 0
                ? await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, id, null, null, null, now, ct) ?? []
                : [];
            affected.RemoveAll(appointment => !request.RemovedMachineIds.Contains(appointment.MachineId));
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            var movedMachines = request.Machines.Where(machine => machine.Id is not null).Select(machine => new Machine
            {
                Id = machine.Id!.Value,
                ColumnIndex = (byte)machine.ColumnIndex!.Value,
                RowIndex = (byte)machine.RowIndex!.Value,
                StackLevel = (byte)machine.StackLevel!.Value
            }).ToList();
            var items = request.Items.Select(item => new LayoutItem
            {
                Type = item.Type!.Value,
                ColumnIndex = (byte?)item.ColumnIndex,
                RowIndex = (byte?)item.RowIndex,
                Wall = item.Wall,
                WallIndex = (byte?)item.WallIndex
            }).ToList();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (affected.Count > 0)
                {
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.MachineRemoved, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                // Removed machines free their places and codes before the others take them.
                foreach (var machineId in request.RemovedMachineIds)
                {
                    await _repository.Machine.DeleteAsync(machineId, dormitory.Id, now, _unitOfWork, ct);
                }

                await _repository.Machine.UpdatePositionsAsync(id, dormitory.Id, movedMachines, _unitOfWork, ct);
                foreach (var machine in request.Machines.Where(machine => machine.Id is null))
                {
                    await _repository.Machine.CreateAsync(new Machine
                    {
                        LaundryRoomId = id,
                        Code = machine.Code.Trim(),
                        Type = machine.Type!.Value,
                        Status = MachineStatus.Available,
                        ColumnIndex = (byte)machine.ColumnIndex!.Value,
                        RowIndex = (byte)machine.RowIndex!.Value,
                        StackLevel = (byte)machine.StackLevel!.Value
                    }, dormitory.Id, _unitOfWork, ct);
                }

                await _repository.LayoutItem.ReplaceAsync(id, dormitory.Id, items, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_machines_laundry_room_id_code"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Aynı kodu taşıyan iki makine olamaz.", ErrorCodes.MachineCodeInUse);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_machines_position"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Yerleşim başka bir pencerede değiştirilmiş. Lütfen sayfayı yenileyip yeniden deneyin.", ErrorCodes.LayoutChanged);
            }
            catch (SqlException ex) when (ex.Number.Equals(51000) && ex.Message.Contains("chk_machines_has_appointments"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Silinen makinelerden birinde süren bir randevu var. Randevu bitince yeniden deneyin.", ErrorCodes.MachineInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"laundry:layout:{id}");

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.MachineRemoved)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }
    }
}
