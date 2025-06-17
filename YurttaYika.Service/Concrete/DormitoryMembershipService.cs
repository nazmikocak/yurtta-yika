using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Generators;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class DormitoryMembershipService : IDormitoryMembershipService
    {
        private static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(7);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;
        private readonly INationalIdHasher _nationalIdHasher;
        private readonly IQrCodeGenerator _qrCodeGenerator;
        private readonly AppSettings _appSettings;
        private readonly ILogger<DormitoryMembershipService> _logger;


        public DormitoryMembershipService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient,
            INationalIdHasher nationalIdHasher,
            IQrCodeGenerator qrCodeGenerator,
            IOptions<AppSettings> appSettings,
            ILogger<DormitoryMembershipService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
            _nationalIdHasher = nationalIdHasher;
            _qrCodeGenerator = qrCodeGenerator;
            _appSettings = appSettings.Value;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<DormitoryMembershipFormResponseDto> GetFormAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            if (user.Membership?.Status is MembershipStatus.Approved)
            {
                throw new ConflictException("Bir yurda zaten kayıtlısınız.", ErrorCodes.AlreadyMember);
            }

            _logger.MembershipFormRead(userId);
            return new DormitoryMembershipFormResponseDto
            {
                NeedsNationalId = user.NationalIdHash is null,
                RoomNumber = user.Membership?.RoomNumber ?? string.Empty,
                RejectionReason = user.Membership?.RejectionReason
            };
        }


        /// <inheritdoc />
        public async Task<DormitoryMembershipResponseDto> CreateAsync(Guid userId, CreateDormitoryMembershipRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            if (user.Membership?.Status is MembershipStatus.Approved)
            {
                throw new ConflictException("Bir yurda zaten kayıtlısınız.", ErrorCodes.AlreadyMember);
            }

            if (user.NationalIdHash is null && !NationalIdValidator.IsValid(request.NationalId ?? string.Empty))
            {
                throw new BadRequestException("Geçerli bir T.C. kimlik numarası girin.", ErrorCodes.InvalidNationalId);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (user.NationalIdHash is null)
                {
                    await _repository.User.UpdateNationalIdAsync(
                        userId,
                        _nationalIdHasher.Hash(request.NationalId!),
                        _nationalIdHasher.GetLastDigits(request.NationalId!),
                        _unitOfWork,
                        ct);
                }

                if (user.Membership?.Status is MembershipStatus.Pending)
                {
                    await _repository.DormitoryMembership.DeleteAsync(user.Membership.Id, _unitOfWork, ct);
                }

                await _repository.DormitoryMembership.CreateAsync(new DormitoryMembership
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DormitoryId = request.DormitoryId!.Value,
                    Status = MembershipStatus.Pending,
                    RoomNumber = request.RoomNumber.Trim()
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_dormitory_memberships_user_id_active"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Başvurunuz az önce değişti. Lütfen sayfayı yenileyin.", ErrorCodes.AlreadyMember);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_national_id_hash"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu T.C. kimlik numarasıyla açılmış bir hesap var. Numara size aitse yurt yönetiminizle görüşün.", ErrorCodes.NationalIdInUse);
            }
            catch (SqlException ex) when (ex.Number is 547 && ex.Message.Contains("fk_dormitory_memberships_dormitory"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new BadRequestException("Seçtiğiniz yurt bulunamadı. Lütfen yurdunuzu yeniden seçin.", ErrorCodes.DormitoryNotFound);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.MembershipCreated(userId, request.DormitoryId!.Value);

            user = await _repository.User.GetByIdAsync(userId, ct);
            return _mapper.Map<DormitoryMembershipResponseDto>(user!.Membership);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembershipResponseDto> RequestRoomAsync(Guid userId, RequestDormitoryMembershipRoomRequestDto request, CancellationToken ct = default)
        {
            var membership = await _repository.DormitoryMembership.GetStudentAsync(userId, ct);
            if (membership is not { Status: MembershipStatus.Approved })
            {
                throw new NotFoundException("Onaylanmış yurt kaydınız bulunamadı.", ErrorCodes.StudentNotFound);
            }

            membership.RequestedRoomNumber = request.RoomNumber.Trim();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.UpdateAsync(membership, _unitOfWork, ct)
                    ?? throw new ConflictException("Kaydınız az önce değişti. Lütfen sayfayı yenileyip yeniden deneyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.RoomChangeRequested(membership.Id, userId);

            var user = await _repository.User.GetByIdAsync(userId, ct);
            return _mapper.Map<DormitoryMembershipResponseDto>(user!.Membership);
        }


        /// <inheritdoc />
        public async Task<StudentMembershipStatsResponseDto> GetStudentStatsAsync(Guid userId, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var totalCount = await _repository.DormitoryMembership.GetStudentCountAsync(dormitory.Id, null, null, null, null, ct);
            var pendingCount = await _repository.DormitoryMembership.GetStudentCountAsync(dormitory.Id, null, StudentStatus.Pending, null, null, ct);

            // A blocked student is still an approved one.
            var stats = new StudentMembershipStatsResponseDto
            {
                TotalCount = totalCount,
                ApprovedCount = totalCount - pendingCount,
                PendingCount = pendingCount,
                BlockedCount = await _repository.DormitoryMembership.GetStudentCountAsync(dormitory.Id, null, StudentStatus.Blocked, null, null, ct)
            };

            _logger.StudentStatsRead(dormitory.Id, userId);
            return stats;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<StudentMembershipResponseDto>> GetAllStudentsAsync(Guid userId, StudentMembershipFilterRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now));
            DateTime? createdFrom = request.CreatedInDays is null ? null : now.AddDays(-request.CreatedInDays.Value);
            var search = request.Search?.Trim();
            var floor = request.Floor?.Trim();
            var memberships = await _repository.DormitoryMembership.GetAllStudentsAsync(
                dormitory.Id, search, request.Status, floor, createdFrom, new DateOnly(today.Year, today.Month, 1),
                request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.DormitoryMembership.GetStudentCountAsync(dormitory.Id, search, request.Status, floor, createdFrom, ct);

            _logger.StudentsRead(memberships.Count, userId);
            return new PaginationResponseDto<StudentMembershipResponseDto>
            {
                Items = _mapper.Map<List<StudentMembershipResponseDto>>(memberships),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<StudentMembershipResponseDto> GetStudentAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.DormitoryMembership.GetStudentAsync(id, ct);
            if (student is null || !student.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            }

            _logger.StudentRead(student.UserId, userId);
            return _mapper.Map<StudentMembershipResponseDto>(student);
        }


        /// <inheritdoc />
        public async Task<StudentMembershipResponseDto> ApproveAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.DormitoryMembership.GetStudentAsync(id, ct);
            if (student is null || !student.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            }

            if (!student.Status.Equals(MembershipStatus.Pending))
            {
                throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);
            }

            student.Status = MembershipStatus.Approved;
            student.ReviewedById = userId;
            student.ReviewedAt = DateTime.UtcNow;
            student.ReviewedBy = manager;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.UpdateAsync(student, _unitOfWork, ct)
                    ?? throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.MembershipApproved(student.Id, student.UserId, userId);

            try
            {
                await _mailClient.SendApplicationApprovedAsync(student.User!.Email, student.User!.FirstName, dormitory.Name);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("Başvuru onaylandı ancak öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent, ex);
            }

            return _mapper.Map<StudentMembershipResponseDto>(student);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembershipResponseDto> RejectAsync(Guid userId, Guid id, RejectDormitoryMembershipRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.DormitoryMembership.GetStudentAsync(id, ct);
            if (student is null || !student.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            }

            if (!student.Status.Equals(MembershipStatus.Pending))
            {
                throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);
            }

            student.Status = MembershipStatus.Rejected;
            student.RejectionReason = request.Reason.Trim();
            student.ReviewedById = userId;
            student.ReviewedAt = DateTime.UtcNow;
            student.Dormitory = dormitory;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.UpdateAsync(student, _unitOfWork, ct)
                    ?? throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.MembershipRejected(student.Id, student.UserId, userId);

            try
            {
                await _mailClient.SendApplicationRejectedAsync(student.User!.Email, student.User!.FirstName, dormitory.Name, student.RejectionReason);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("Başvuru reddedildi ancak öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent, ex);
            }

            return _mapper.Map<DormitoryMembershipResponseDto>(student);
        }


        /// <inheritdoc />
        public async Task<StudentMembershipResponseDto> UpdateRoomAsync(Guid userId, Guid id, UpdateDormitoryMembershipRoomRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.DormitoryMembership.GetStudentAsync(id, ct);
            if (student is not { Status: MembershipStatus.Approved } || !student.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            }

            student.RoomNumber = request.RoomNumber.Trim();
            student.RequestedRoomNumber = null;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.UpdateAsync(student, _unitOfWork, ct)
                    ?? throw new ConflictException("Öğrencinin kaydı az önce değişti. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.MembershipRoomUpdated(student.Id, student.UserId, userId);
            return _mapper.Map<StudentMembershipResponseDto>(student);
        }


        /// <inheritdoc />
        public async Task DeleteStudentAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.DormitoryMembership.GetStudentAsync(id, ct);
            if (student is null || !student.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            }

            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, null, null, id, null, ct) ?? [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu öğrencinin {affected.Count} gelecek randevusu iptal edilecek ve kendisine e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (affected.Count > 0)
                {
                    affected.ForEach(appointment =>
                    {
                        appointment.Status = AppointmentStatus.Cancelled;
                        appointment.CancelledById = userId;
                        appointment.CancellationReason = CancellationReason.ByManager;
                    });
                    var cancelled = await _repository.Appointment.BulkUpdateAsync(affected, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _repository.DormitoryMembership.DeleteAsync(student.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.StudentDeleted(student.UserId, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ByManager)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Değişiklik kaydedildi ancak iptal edilen randevular için öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<AttendantMembershipResponseDto>> GetAllAttendantsAsync(Guid userId, AttendantMembershipFilterRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var search = request.Search?.Trim();
            var memberships = await _repository.DormitoryMembership.GetAllAttendantsAsync(
                dormitory.Id, search, request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.DormitoryMembership.GetAttendantCountAsync(dormitory.Id, search, ct);

            _logger.AttendantsRead(memberships.Count, userId);
            return new PaginationResponseDto<AttendantMembershipResponseDto>
            {
                Items = _mapper.Map<List<AttendantMembershipResponseDto>>(memberships),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<AttendantMembershipResponseDto> InviteAttendantAsync(Guid userId, InviteAttendantRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var address = request.Email.Trim().ToLowerInvariant();

            // Only a student who has never verified the address gives way to the invitation.
            var existing = await _repository.User.GetByEmailAsync(address, ct);
            if (existing is not null and not { IsEmailVerified: false, Role: UserRole.Student })
            {
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }

            var token = TokenHasher.CreateToken();
            var user = new User
            {
                Id = Guid.NewGuid(),
                Role = UserRole.LaundryAttendant,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = address
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (existing is not null)
                {
                    await _repository.User.DeleteAsync(existing.Id, _unitOfWork, ct);
                }

                await _repository.User.CreateAsync(user, _unitOfWork, ct);
                await _repository.DormitoryMembership.CreateAttendantAsync(new DormitoryMembership
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    DormitoryId = dormitory.Id,
                    CardKey = TokenHasher.CreateToken()
                }, _unitOfWork, ct);
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Purpose = VerificationPurpose.Invitation,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(InvitationLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_email"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AttendantInvited(user.Id, userId);

            try
            {
                await _mailClient.SendAttendantInvitationAsync(address, request.FirstName.Trim(), dormitory.Name, token);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("Görevli eklendi ancak davet e-postası gönderilemedi. Daveti yeniden gönderin.", ErrorCodes.EmailNotSent, ex);
            }

            return _mapper.Map<AttendantMembershipResponseDto>(await _repository.DormitoryMembership.GetAttendantAsync(user.Id, ct));
        }


        /// <inheritdoc />
        public async Task ResendInvitationAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.DormitoryMembership.GetAttendantAsync(id, ct);
            if (attendant is null || !attendant.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            }
            if (attendant.User!.HasJoined)
            {
                throw new ConflictException("Görevli daveti zaten kabul etti.", ErrorCodes.InvitationAlreadyAccepted);
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = attendant.UserId,
                    Purpose = VerificationPurpose.Invitation,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(InvitationLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AttendantInvitationRenewed(attendant.UserId, userId);

            try
            {
                await _mailClient.SendAttendantInvitationAsync(attendant.User!.Email, attendant.User!.FirstName, dormitory.Name, token);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
            }
        }


        /// <inheritdoc />
        public async Task<AttendantMembershipResponseDto> UpdateAttendantAsync(Guid userId, Guid id, UpdateAttendantRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.DormitoryMembership.GetAttendantAsync(id, ct);
            if (attendant is null || !attendant.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            }
            var user = await _repository.User.GetByIdAsync(attendant.UserId, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.UpdateAsync(user, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AttendantUpdated(attendant.UserId, userId);
            return _mapper.Map<AttendantMembershipResponseDto>(await _repository.DormitoryMembership.GetAttendantAsync(id, ct));
        }


        /// <inheritdoc />
        public async Task DeleteAttendantAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.DormitoryMembership.GetAttendantAsync(id, ct);
            if (attendant is null || !attendant.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.DeleteAsync(attendant.UserId, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.AttendantDeleted(attendant.UserId, userId);
        }


        /// <inheritdoc />
        public async Task<AttendantCardResponseDto> GetCardAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.DormitoryMembership.GetAttendantAsync(id, ct);
            if (attendant is null || !attendant.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            }
            var qrCode = _qrCodeGenerator.CreatePng($"{_appSettings.BaseUrl}/kart/{attendant.CardKey}");

            _logger.AttendantCardRead(attendant.UserId, userId);
            return new AttendantCardResponseDto
            {
                FullName = $"{attendant.User!.FirstName} {attendant.User!.LastName}",
                DormitoryName = attendant.Dormitory!.Name,
                CardCode = $"{attendant.Dormitory!.CardPrefix} {attendant.CardNumber:D4}",
                QrCode = Convert.ToBase64String(qrCode)
            };
        }


        /// <inheritdoc />
        public async Task<CardVerificationResponseDto> VerifyCardAsync(string cardKey, CancellationToken ct = default)
        {
            var attendant = await _repository.DormitoryMembership.GetAttendantByCardKeyAsync(cardKey, ct);
            if (attendant is null)
            {
                _logger.AttendantCardUnrecognized();
                return new CardVerificationResponseDto { IsValid = false };
            }

            _logger.AttendantCardVerified(attendant.UserId);
            return new CardVerificationResponseDto
            {
                IsValid = true,
                FullName = $"{attendant.User!.FirstName} {attendant.User!.LastName}",
                DormitoryName = attendant.Dormitory!.Name,
                CardCode = $"{attendant.Dormitory!.CardPrefix} {attendant.CardNumber:D4}"
            };
        }
    }
}
