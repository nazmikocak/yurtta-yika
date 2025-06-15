using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class DashboardService : IDashboardService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;


        public DashboardService(
            IRepositoryManager repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<SuperAdminDashboardResponseDto> GetSuperAdminAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            return _mapper.Map<SuperAdminDashboardResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<ManagerDashboardResponseDto> GetManagerAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            return _mapper.Map<ManagerDashboardResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<AttendantDashboardResponseDto> GetAttendantAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            return _mapper.Map<AttendantDashboardResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<StudentDashboardResponseDto> GetStudentAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            var upcoming = await _repository.Appointment.GetAllByUserIdAsync(userId, true, null, 1, 1, ct);

            return _mapper.Map<StudentDashboardResponseDto>(user) with
            {
                NextAppointment = _mapper.Map<AppointmentResponseDto?>(upcoming?.FirstOrDefault())
            };
        }
    }
}
