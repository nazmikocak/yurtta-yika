using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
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


        public UserService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default)
        {
            var page = await _repository.User.GetAllAsync(
                request.Search?.Trim(), request.Role, request.DormitoryId, request.IsActive, request.Sort, request.Direction, request.Page, request.PageSize, ct);

            return new PaginationResponseDto<UserResponseDto>
            {
                Items = _mapper.Map<List<UserResponseDto>>(page?.Items ?? []),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = page?.TotalCount ?? 0 }
            };
        }


        /// <inheritdoc />
        public async Task UpdateActiveAsync(Guid userId, Guid id, UpdateUserActiveRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.", ErrorCodes.UserNotFound);
            if (user.Role is UserRole.SuperAdmin)
            {
                throw new ConflictException("Süper admin hesabı buradan değiştirilemez.", ErrorCodes.ProtectedAccount);
            }

            var now = DateTime.UtcNow;
            var affected = !request.IsActive!.Value && user is { Role: UserRole.Student, Membership.Status: MembershipStatus.Approved }
                ? await _repository.Appointment.GetAllUpcomingAsync(user.Membership.DormitoryId, null, null, id, null, now, ct) ?? []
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
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), user.Membership!.DormitoryId, userId, CancellationReason.ByManager, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _repository.User.UpdateActiveAsync(user.Id, request.IsActive!.Value, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ByManager)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Değişiklik kaydedildi ancak iptal edilen randevular için öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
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

            var now = DateTime.UtcNow;
            var affected = user is { Role: UserRole.Student, Membership.Status: MembershipStatus.Approved }
                ? await _repository.Appointment.GetAllUpcomingAsync(user.Membership.DormitoryId, null, null, id, null, now, ct) ?? []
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
                    var cancelled = await _repository.Appointment.CancelAllAsync(
                        affected.Select(appointment => appointment.Id).ToList(), user.Membership!.DormitoryId, userId, CancellationReason.ByManager, now, _unitOfWork, ct);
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

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.ByManager)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException("Değişiklik kaydedildi ancak iptal edilen randevular için öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }
    }
}
