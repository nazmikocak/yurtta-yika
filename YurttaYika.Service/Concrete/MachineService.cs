using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class MachineService : IMachineService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly IMailClient _mailClient;
        private readonly ILogger<MachineService> _logger;


        public MachineService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper, ICacheProvider cache, IMailClient mailClient, ILogger<MachineService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _mailClient = mailClient;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<List<MachineResponseDto>> GetAllAsync(Guid userId, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var machines = await _repository.Machine.GetAllByDormitoryIdAsync(dormitory.Id, ct) ?? [];
            _logger.MachinesRead(machines.Count, userId);
            return _mapper.Map<List<MachineResponseDto>>(machines);
        }


        /// <inheritdoc />
        public async Task<MachineResponseDto> UpdateAsync(Guid userId, Guid id, UpdateMachineRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var machine = await _repository.Machine.GetByIdAsync(id, ct);
            if (machine is null || !machine.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Makine bulunamadı.", ErrorCodes.MachineNotFound);
            }

            // Students booked a working machine of one type; either change makes their bookings useless.
            var isTypeChanged = !machine.Type.Equals(request.Type!.Value);
            var reason = isTypeChanged ? CancellationReason.MachineRemoved : CancellationReason.MachineFault;
            var affected = isTypeChanged || !request.Status!.Value.Equals(MachineStatus.Available)
                ? await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, null, id, null, null, ct) ?? []
                : [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            machine.Code = request.Code.Trim();
            machine.Type = request.Type!.Value;
            machine.Status = request.Status!.Value;
            machine.BrandModel = string.IsNullOrWhiteSpace(request.BrandModel) ? null : request.BrandModel.Trim();
            machine.CapacityKg = (byte?)request.CapacityKg;
            machine.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                machine = await _repository.Machine.UpdateAsync(machine, _unitOfWork, ct);
                if (affected.Count > 0)
                {
                    affected.ForEach(appointment =>
                    {
                        appointment.Status = AppointmentStatus.Cancelled;
                        appointment.CancelledById = userId;
                        appointment.CancellationReason = reason;
                    });
                    var cancelled = await _repository.Appointment.BulkUpdateAsync(affected, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_machines_laundry_room_id_code"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu kodu taşıyan başka bir makine var. Lütfen başka bir kod girin.", ErrorCodes.MachineCodeInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"laundry:layout:{machine.LaundryRoomId}");
            _logger.MachineUpdated(id, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), reason)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }

            return _mapper.Map<MachineResponseDto>(machine);
        }
    }
}
