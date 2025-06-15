using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class StudentService : IStudentService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;


        public StudentService(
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
        public async Task<StudentStatsResponseDto> GetStatsAsync(Guid userId, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            return await _repository.Student.GetStatsByDormitoryIdAsync(dormitory.Id, DateTime.UtcNow, ct);
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<StudentResponseDto>> GetAllAsync(Guid userId, StudentFilterRequestDto request, CancellationToken ct = default)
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
            var page = await _repository.Student.GetAllByDormitoryIdAsync(
                dormitory.Id, request.Search?.Trim(), request.Status, request.Floor?.Trim(), createdFrom, new DateOnly(today.Year, today.Month, 1), now,
                request.Sort, request.Direction, request.Page, request.PageSize, ct);

            return new PaginationResponseDto<StudentResponseDto>
            {
                Items = _mapper.Map<List<StudentResponseDto>>(page?.Items ?? []),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = page?.TotalCount ?? 0 }
            };
        }


        /// <inheritdoc />
        public async Task<StudentResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.Student.GetByIdAsync(id, dormitory.Id, DateTime.UtcNow, ct)
                ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);

            return _mapper.Map<StudentResponseDto>(student);
        }


        /// <inheritdoc />
        public async Task ApproveAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.Student.GetByIdAsync(id, dormitory.Id, DateTime.UtcNow, ct)
                ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.ApproveAsync(id, dormitory.Id, userId, DateTime.UtcNow, _unitOfWork, ct)
                    ?? throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            try
            {
                await _mailClient.SendApplicationApprovedAsync(student.Email, student.FirstName, dormitory.Name);
            }
            catch (Exception)
            {
                throw new BadGatewayException("Başvuru onaylandı ancak öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task RejectAsync(Guid userId, Guid id, RejectApplicationRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var student = await _repository.Student.GetByIdAsync(id, dormitory.Id, DateTime.UtcNow, ct)
                ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);
            var reason = request.Reason.Trim();

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.RejectAsync(id, dormitory.Id, reason, userId, DateTime.UtcNow, _unitOfWork, ct)
                    ?? throw new ConflictException("Bu başvuru az önce sonuçlandı veya öğrenci başvurusunu değiştirdi. Lütfen listeyi yenileyin.", ErrorCodes.ApplicationNotPending);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            try
            {
                await _mailClient.SendApplicationRejectedAsync(student.Email, student.FirstName, dormitory.Name, reason);
            }
            catch (Exception)
            {
                throw new BadGatewayException("Başvuru reddedildi ancak öğrenciye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task UpdateRoomAsync(Guid userId, Guid id, UpdateStudentRoomRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            _ = await _repository.Student.GetByIdAsync(id, dormitory.Id, DateTime.UtcNow, ct)
                ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                _ = await _repository.DormitoryMembership.UpdateRoomAsync(id, dormitory.Id, request.RoomNumber.Trim(), _unitOfWork, ct)
                    ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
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

            _ = await _repository.Student.GetByIdAsync(id, dormitory.Id, DateTime.UtcNow, ct)
                ?? throw new NotFoundException("Öğrenci bulunamadı.", ErrorCodes.StudentNotFound);

            var now = DateTime.UtcNow;
            var affected = await _repository.Appointment.GetAllUpcomingAsync(dormitory.Id, null, null, id, null, now, ct) ?? [];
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
                        affected.Select(appointment => appointment.Id).ToList(), dormitory.Id, userId, CancellationReason.ByManager, now, _unitOfWork, ct);
                    affected.RemoveAll(appointment => !cancelled.Exists(item => item.Id.Equals(appointment.Id)));
                }

                await _repository.DormitoryMembership.DeleteAsync(id, dormitory.Id, _unitOfWork, ct);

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
