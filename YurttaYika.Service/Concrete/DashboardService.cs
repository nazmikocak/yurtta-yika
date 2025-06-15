using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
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
        public async Task<DashboardResponseDto> GetAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);

            var upcoming = user.Role is UserRole.Student
                ? await _repository.Appointment.GetAllByUserIdAsync(userId, true, null, 1, 1, ct)
                : null;

            return _mapper.Map<DashboardResponseDto>(user) with
            {
                NextAppointment = _mapper.Map<AppointmentResponseDto?>(upcoming?.FirstOrDefault())
            };
        }
    }
}
