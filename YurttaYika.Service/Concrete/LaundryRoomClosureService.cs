using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class LaundryRoomClosureService : ILaundryRoomClosureService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;
        private readonly ILogger<LaundryRoomClosureService> _logger;


        public LaundryRoomClosureService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient,
            ILogger<LaundryRoomClosureService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoomClosureResponseDto>> GetAllAsync(Guid userId, Guid laundryRoomId, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(laundryRoomId, ct);
            if (laundryRoom is null || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(laundryRoom.Id, today, ct) ?? [];
            _logger.LaundryRoomClosuresRead(closures.Count, laundryRoomId, userId);
            return _mapper.Map<List<LaundryRoomClosureResponseDto>>(closures);
        }


        /// <inheritdoc />
        public async Task<LaundryRoomClosureResponseDto> CreateAsync(Guid userId, Guid laundryRoomId, CreateLaundryRoomClosureRequestDto request, bool cancelAppointments, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(laundryRoomId, ct);
            if (laundryRoom is null || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);
            }

            var now = DateTime.UtcNow;
            var closedOn = request.ClosedOn!.Value;
            if (closedOn < DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(now)))
            {
                throw new BadRequestException("Geçmiş bir tarih kapatılamaz. Lütfen bugünü veya sonraki bir günü seçin.", ErrorCodes.ClosureInPast);
            }

            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, laundryRoomId, null, null, closedOn, ct) ?? [];
            if (affected.Count > 0 && !cancelAppointments)
            {
                throw new ConflictException($"Bu değişiklikle {affected.Count} gelecek randevu iptal edilecek ve öğrencilere e-posta gönderilecek.", ErrorCodes.AppointmentsAffected);
            }

            var closure = new LaundryRoomClosure
            {
                Id = Guid.NewGuid(),
                LaundryRoomId = laundryRoom.Id,
                ClosedOn = closedOn,
                Reason = request.Reason.Trim()
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                closure = await _repository.LaundryRoomClosure.CreateAsync(closure, _unitOfWork, ct);
                if (affected.Count > 0)
                {
                    affected.ForEach(appointment =>
                    {
                        appointment.Status = AppointmentStatus.Cancelled;
                        appointment.CancelledById = userId;
                        appointment.CancellationReason = CancellationReason.RoomClosed;
                    });
                    var cancelled = await _repository.Appointment.BulkUpdateAsync(affected, _unitOfWork, ct);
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

            _logger.LaundryRoomClosureCreated(closure.Id, laundryRoomId, affected.Count, userId);

            var unsentCount = affected.Count > 0
                ? await _mailClient.SendAppointmentsCancelledAsync(_mapper.Map<List<AppointmentResponseDto>>(affected), CancellationReason.RoomClosed)
                : 0;
            if (unsentCount > 0)
            {
                throw new BadGatewayException($"Değişiklik kaydedildi ancak randevusu iptal edilen {unsentCount} öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }

            return _mapper.Map<LaundryRoomClosureResponseDto>(closure);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid userId, Guid laundryRoomId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var laundryRoom = await _repository.LaundryRoom.GetByIdAsync(laundryRoomId, ct);
            if (laundryRoom is null || !laundryRoom.DormitoryId.Equals(dormitory.Id))
            {
                throw new NotFoundException("Çamaşırhane bulunamadı.", ErrorCodes.LaundryRoomNotFound);
            }

            var today = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var closures = await _repository.LaundryRoomClosure.GetAllByLaundryRoomIdAsync(laundryRoomId, today, ct) ?? [];
            var closure = closures.Find(item => item.Id.Equals(id))
                ?? throw new NotFoundException("Kapalı gün bulunamadı.", ErrorCodes.ClosureNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.LaundryRoomClosure.DeleteAsync(closure.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.LaundryRoomClosureDeleted(id, laundryRoomId, userId);
        }
    }
}
