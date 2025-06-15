using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Generators;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class AttendantService : IAttendantService
    {
        private static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(7);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;
        private readonly IQrCodeGenerator _qrCodeGenerator;
        private readonly AppSettings _appSettings;


        public AttendantService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient,
            IQrCodeGenerator qrCodeGenerator,
            IOptions<AppSettings> appSettings)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
            _qrCodeGenerator = qrCodeGenerator;
            _appSettings = appSettings.Value;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<AttendantResponseDto>> GetAllAsync(Guid userId, AttendantFilterRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var page = await _repository.Attendant.GetAllByDormitoryIdAsync(
                dormitory.Id, request.Search?.Trim(), request.Sort, request.Direction, request.Page, request.PageSize, ct);

            return new PaginationResponseDto<AttendantResponseDto>
            {
                Items = _mapper.Map<List<AttendantResponseDto>>(page?.Items ?? []),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = page?.TotalCount ?? 0 }
            };
        }


        /// <inheritdoc />
        public async Task InviteAsync(Guid userId, InviteAttendantRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var address = request.Email.Trim().ToLowerInvariant();

            // Only a student who has never verified the address gives way to the invitation.
            var existing = await _repository.User.GetByEmailAsync(address, ct);
            if (existing is not null and not { IsEmailVerified: false, Role: UserRole.Student })
            {
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (existing is not null)
                {
                    await _repository.User.DeleteAsync(existing.Id, _unitOfWork, ct);
                }

                var user = await _repository.User.CreateAsync(new User
                {
                    Role = UserRole.LaundryAttendant,
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    Email = address
                }, _unitOfWork, ct);
                await _repository.DormitoryMembership.CreateAttendantAsync(user.Id, dormitory.Id, TokenHasher.CreateToken(), _unitOfWork, ct);
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    UserId = user.Id,
                    Purpose = VerificationPurpose.Invitation,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(InvitationLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_email"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            try
            {
                await _mailClient.SendAttendantInvitationAsync(address, request.FirstName.Trim(), dormitory.Name, token);
            }
            catch (Exception)
            {
                throw new BadGatewayException("Görevli eklendi ancak davet e-postası gönderilemedi. Daveti yeniden gönderin.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task ResendInvitationAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.Attendant.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            if (attendant.HasJoined)
            {
                throw new ConflictException("Görevli daveti zaten kabul etti.", ErrorCodes.InvitationAlreadyAccepted);
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    UserId = attendant.Id,
                    Purpose = VerificationPurpose.Invitation,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(InvitationLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            try
            {
                await _mailClient.SendAttendantInvitationAsync(attendant.Email, attendant.FirstName, dormitory.Name, token);
            }
            catch (Exception)
            {
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent);
            }
        }


        /// <inheritdoc />
        public async Task UpdateAsync(Guid userId, Guid id, UpdateAttendantRequestDto request, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.Attendant.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            var user = await _repository.User.GetByIdAsync(attendant.Id, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();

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
        public async Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.Attendant.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.DeleteAsync(attendant.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }


        /// <inheritdoc />
        public async Task<AttendantCardResponseDto> GetCardAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var manager = await _repository.User.GetByIdAsync(userId, ct);
            var dormitory = manager?.Membership is { Status: MembershipStatus.Approved } ? manager.Membership.Dormitory : null;
            if (dormitory is null)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var attendant = await _repository.Attendant.GetByIdAsync(id, dormitory.Id, ct)
                ?? throw new NotFoundException("Görevli bulunamadı.", ErrorCodes.AttendantNotFound);
            var qrCode = _qrCodeGenerator.CreatePng($"{_appSettings.BaseUrl}/kart/{attendant.CardKey}");

            return new AttendantCardResponseDto
            {
                FullName = $"{attendant.FirstName} {attendant.LastName}",
                DormitoryName = attendant.DormitoryName,
                CardCode = $"{attendant.CardPrefix} {attendant.CardNumber:D4}",
                QrCode = Convert.ToBase64String(qrCode)
            };
        }


        /// <inheritdoc />
        public async Task<CardVerificationResponseDto> VerifyCardAsync(string cardKey, CancellationToken ct = default)
        {
            var attendant = await _repository.Attendant.GetByCardKeyAsync(cardKey, ct);
            if (attendant is null)
            {
                return new CardVerificationResponseDto { IsValid = false };
            }

            return new CardVerificationResponseDto
            {
                IsValid = true,
                FullName = $"{attendant.FirstName} {attendant.LastName}",
                DormitoryName = attendant.DormitoryName,
                CardCode = $"{attendant.CardPrefix} {attendant.CardNumber:D4}"
            };
        }
    }
}
