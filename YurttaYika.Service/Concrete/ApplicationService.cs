using Microsoft.Data.SqlClient;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class ApplicationService : IApplicationService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INationalIdHasher _nationalIdHasher;


        public ApplicationService(IRepositoryManager repository, IUnitOfWork unitOfWork, INationalIdHasher nationalIdHasher)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _nationalIdHasher = nationalIdHasher;
        }


        /// <inheritdoc />
        public async Task<ApplicationFormResponseDto> GetFormAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            if (user.Membership?.Status is MembershipStatus.Approved)
            {
                throw new ConflictException("Bir yurda zaten kayıtlısınız.", ErrorCodes.AlreadyMember);
            }

            return new ApplicationFormResponseDto
            {
                NeedsNationalId = user.NationalIdHash is null,
                RoomNumber = user.Membership?.RoomNumber ?? string.Empty,
                RejectionReason = user.Membership?.RejectionReason
            };
        }


        /// <inheritdoc />
        public async Task CreateAsync(Guid userId, CreateApplicationRequestDto request, CancellationToken ct = default)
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
                    await _repository.DormitoryMembership.DeleteAsync(userId, user.Membership.DormitoryId, _unitOfWork, ct);
                }

                await _repository.DormitoryMembership.CreateAsync(new DormitoryMembership
                {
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
        }
    }
}
