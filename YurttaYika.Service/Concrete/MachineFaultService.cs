using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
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
    public sealed class MachineFaultService : IMachineFaultService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly IMailClient _mailClient;
        private readonly ILogger<MachineFaultService> _logger;


        public MachineFaultService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper, ICacheProvider cache, IMailClient mailClient, ILogger<MachineFaultService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _mailClient = mailClient;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<MachineFaultResponseDto>> GetAllAsync(Guid userId, MachineFaultFilterRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var faults = await _repository.MachineFault.GetAllByDormitoryIdAsync(
                dormitory.Id, request.Status, request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.MachineFault.GetCountByDormitoryIdAsync(dormitory.Id, request.Status, ct);

            _logger.MachineFaultsRead(faults.Count, userId);
            return new PaginationResponseDto<MachineFaultResponseDto>
            {
                Items = _mapper.Map<List<MachineFaultResponseDto>>(faults),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<MachineFaultResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var fault = await _repository.MachineFault.GetByIdAsync(id, ct);
            if (fault is null || !fault.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Arıza kaydı bulunamadı.", ErrorCodes.FaultNotFound);
            }

            _logger.MachineFaultRead(id, userId);
            return _mapper.Map<MachineFaultResponseDto>(fault);
        }


        /// <inheritdoc />
        public async Task<MachineFaultResponseDto> CreateAsync(Guid userId, CreateMachineFaultRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var staff = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = staff?.Membership is { Status: MembershipStatus.Approved } ? staff.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Bağlı olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var machine = await _repository.Machine.GetByIdAsync(request.MachineId!.Value, ct);
            if (machine is null || !machine.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Makine bulunamadı.", ErrorCodes.MachineNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, null, machine.Id, null, today, ct) ?? [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu makinedeki bugünkü {affected.Count} randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            var laundryRoom = machine.LaundryRoom;
            MachineFault fault;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                fault = await _repository.MachineFault.CreateAsync(new MachineFault
                {
                    Id = Guid.NewGuid(),
                    MachineId = machine.Id,
                    ReportedById = userId,
                    Problem = request.Problem!.Value,
                    Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
                }, _unitOfWork, ct);

                machine.Status = MachineStatus.Faulty;
                machine = await _repository.Machine.UpdateAsync(machine, _unitOfWork, ct);

                if (affected.Count > 0)
                {
                    affected.ForEach(appointment =>
                    {
                        appointment.Status = AppointmentStatus.Cancelled;
                        appointment.CancelledById = userId;
                        appointment.CancellationReason = CancellationReason.MachineFault;
                    });
                    var cancelled = await _repository.Appointment.BulkUpdateAsync(affected, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_machine_faults_machine_id_open"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu makine için henüz giderilmemiş bir arıza kaydı var.", ErrorCodes.FaultAlreadyOpen);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"laundry:layout:{machine.LaundryRoomId}");
            _logger.MachineFaultCreated(fault.Id, machine.Id, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.MachineFault)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Arıza bildirildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }

            machine.LaundryRoom = laundryRoom;
            fault.Machine = machine;
            fault.ReportedBy = staff;
            return _mapper.Map<MachineFaultResponseDto>(fault);
        }


        /// <inheritdoc />
        public async Task<MachineFaultResponseDto> UpdateAsync(Guid userId, Guid id, UpdateMachineFaultRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var fault = await _repository.MachineFault.GetByIdAsync(id, ct);
            if (fault is null || !fault.Machine!.LaundryRoom!.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Arıza kaydı bulunamadı.", ErrorCodes.FaultNotFound);
            }

            if (fault.Status is MachineFaultStatus.Resolved)
            {
                throw new ConflictException("Bu arıza daha önce giderilmiş.", ErrorCodes.FaultAlreadyResolved);
            }

            var isResolved = request.Status is MachineFaultStatus.Resolved;
            var machine = isResolved ? await _repository.Machine.GetByIdAsync(fault.MachineId, ct) : null;
            fault.Status = request.Status!.Value;
            fault.ResolvedById = isResolved ? userId : null;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                var updated = await _repository.MachineFault.UpdateAsync(fault, _unitOfWork, ct);
                fault.ResolvedAt = updated.ResolvedAt;

                // A machine that the manager has put into maintenance stays closed.
                if (machine is { Status: MachineStatus.Faulty })
                {
                    machine.Status = MachineStatus.Available;
                    await _repository.Machine.UpdateAsync(machine, _unitOfWork, ct);
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            if (machine is not null)
            {
                _cache.Remove($"laundry:layout:{machine.LaundryRoomId}");
            }

            _logger.MachineFaultUpdated(id, fault.Status, userId);
            return _mapper.Map<MachineFaultResponseDto>(fault);
        }
    }
}
