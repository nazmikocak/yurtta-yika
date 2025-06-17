using AutoMapper;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class UserService : IUserService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;
        private readonly ILogger<UserService> _logger;


        public UserService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient,
            ILogger<UserService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default)
        {
            var search = request.Search?.Trim();
            var users = await _repository.User.GetAllAsync(
                search, request.Role, request.DormitoryId, request.IsActive, request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.User.GetCountAsync(search, request.Role, request.DormitoryId, request.IsActive, ct);

            _logger.UsersRead(users.Count);
            return new PaginationResponseDto<UserResponseDto>
            {
                Items = _mapper.Map<List<UserResponseDto>>(users),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<UserResponseDto> UpdateActiveAsync(Guid userId, Guid id, UpdateUserActiveRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.", ErrorCodes.UserNotFound);
            if (user.Role is UserRole.SuperAdmin)
            {
                throw new ConflictException("Süper admin hesabı buradan değiştirilemez.", ErrorCodes.ProtectedAccount);
            }

            var affected = !request.IsActive!.Value && user is { Role: UserRole.Student, Membership.Status: MembershipStatus.Approved }
                ? await _repository.Appointment.GetAllUpcomingAsync(user.Membership.DormitoryId, null, null, id, null, ct) ?? []
                : [];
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

                await _repository.User.UpdateActiveAsync(user.Id, request.IsActive!.Value, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
                user.IsActive = request.IsActive!.Value;
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.UserActivityUpdated(id, user.IsActive, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ByManager)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Değişiklik kaydedildi ancak iptal edilen randevular için öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }

            return _mapper.Map<UserResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid userId, Guid id, bool cancelAppointments, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.", ErrorCodes.UserNotFound);
            if (user.Role is UserRole.SuperAdmin)
            {
                throw new ConflictException("Süper admin hesabı buradan değiştirilemez.", ErrorCodes.ProtectedAccount);
            }

            var affected = user is { Role: UserRole.Student, Membership.Status: MembershipStatus.Approved }
                ? await _repository.Appointment.GetAllUpcomingAsync(user.Membership.DormitoryId, null, null, id, null, ct) ?? []
                : [];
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

                await _repository.User.DeleteAsync(user.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.UserDeleted(id, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ByManager)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Değişiklik kaydedildi ancak iptal edilen randevular için öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task<UserAccountResponseDto> GetAccountAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            _logger.UserAccountRead(userId);
            return _mapper.Map<UserAccountResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<ChangePasswordPageResponseDto> GetPasswordPageAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            _logger.PasswordPageRead(userId);
            return new ChangePasswordPageResponseDto { HasPassword = user.PasswordHash is not null };
        }


        /// <inheritdoc />
        public async Task<UserAccountResponseDto> UpdateAccountAsync(Guid userId, UpdateUserAccountRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            var isApprovedStudent = user.Role is UserRole.Student && user.Membership?.Status is MembershipStatus.Approved;
            user.FirstName = isApprovedStudent ? user.FirstName : request.FirstName.Trim();
            user.LastName = isApprovedStudent ? user.LastName : request.LastName.Trim();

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

            _logger.UserAccountUpdated(userId);
            return _mapper.Map<UserAccountResponseDto>(user);
        }
    }
}
