using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class AccountService : IAccountService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public AccountService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<HomeResponseDto> GetHomeAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            var upcoming = user.Role is UserRole.Student
                ? await _repository.Appointment.GetAllByUserIdAsync(userId, true, null, DateTime.UtcNow, 1, 1, ct)
                : null;

            return _mapper.Map<HomeResponseDto>(user) with
            {
                NextAppointment = _mapper.Map<AppointmentResponseDto?>(upcoming?.Items.FirstOrDefault())
            };
        }


        /// <inheritdoc />
        public async Task<AccountResponseDto> GetAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            return _mapper.Map<AccountResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task UpdateAsync(Guid userId, UpdateAccountRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            var isApprovedStudent = user.Role is UserRole.Student && user.Membership?.Status is MembershipStatus.Approved;
            user.FirstName = isApprovedStudent ? user.FirstName : request.FirstName.Trim();
            user.LastName = isApprovedStudent ? user.LastName : request.LastName.Trim();
            user.ReceivesAnnouncementEmails = request.ReceivesAnnouncementEmails;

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
        }


        /// <inheritdoc />
        public async Task RequestRoomChangeAsync(Guid userId, RequestRoomChangeRequestDto request, CancellationToken ct = default)
        {
            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.RequestRoomAsync(userId, request.RoomNumber.Trim(), _unitOfWork, ct)
                    ?? throw new NotFoundException("Onaylanmış yurt kaydınız bulunamadı.", ErrorCodes.StudentNotFound);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }
    }
}
