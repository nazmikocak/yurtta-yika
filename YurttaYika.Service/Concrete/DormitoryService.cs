using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class DormitoryService : IDormitoryService
    {
        private static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(7);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;
        private readonly ILogger<DormitoryService> _logger;


        public DormitoryService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IMailClient mailClient,
            ILogger<DormitoryService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<DormitoryStatsResponseDto> GetStatsAsync(CancellationToken ct = default)
        {
            var stats = new DormitoryStatsResponseDto
            {
                TotalCount = await _repository.Dormitory.GetCountAsync(null, null, null, null, ct),
                ActiveCount = await _repository.Dormitory.GetCountAsync(null, null, null, DormitoryStatus.Active, ct),
                SetupCount = await _repository.Dormitory.GetCountAsync(null, null, null, DormitoryStatus.Setup, ct),
                CityCount = await _repository.Dormitory.GetCityCountAsync(ct)
            };

            _logger.DormitoryStatsRead();
            return stats;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<DormitoryResponseDto>> GetAllAsync(DormitoryFilterRequestDto request, CancellationToken ct = default)
        {
            var search = request.Search?.Trim();
            var dormitories = await _repository.Dormitory.GetAllAsync(
                search, request.CityId, request.DistrictId, request.Status, request.Sort, request.Direction, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.Dormitory.GetCountAsync(search, request.CityId, request.DistrictId, request.Status, ct);

            _logger.DormitoriesRead(dormitories.Count);
            return new PaginationResponseDto<DormitoryResponseDto>
            {
                Items = _mapper.Map<List<DormitoryResponseDto>>(dormitories),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<DormitoryResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var dormitory = await _repository.Dormitory.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yurt bulunamadı.", ErrorCodes.DormitoryNotFound);

            _logger.DormitoryRead(id);
            return _mapper.Map<DormitoryResponseDto>(dormitory);
        }


        /// <inheritdoc />
        public async Task<DormitoryResponseDto> CreateAsync(CreateDormitoryRequestDto request, CancellationToken ct = default)
        {
            var address = request.ManagerEmail?.Trim().ToLowerInvariant() ?? string.Empty;
            var firstName = request.ManagerFirstName?.Trim() ?? string.Empty;
            var lastName = request.ManagerLastName?.Trim() ?? string.Empty;
            var hasManager = address.Length > 0 || firstName.Length > 0 || lastName.Length > 0;
            if (hasManager && (address.Length.Equals(0) || firstName.Length.Equals(0) || lastName.Length.Equals(0)))
            {
                throw new BadRequestException("Yurt yöneticisinin adını, soyadını ve e-posta adresini birlikte girin.", ErrorCodes.ManagerDetailsMissing);
            }

            // Only a student who has never verified the address gives way to the invitation.
            var existing = hasManager ? await _repository.User.GetByEmailAsync(address, ct) : null;
            if (existing is not null and not { IsEmailVerified: false, Role: UserRole.Student })
            {
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }

            var token = TokenHasher.CreateToken();
            var dormitory = new Dormitory
            {
                Id = Guid.NewGuid(),
                DistrictId = request.DistrictId!.Value,
                Name = request.Name.Trim(),
                Address = request.Address.Trim(),
                CardPrefix = request.CardPrefix,
                Status = DormitoryStatus.Setup
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Dormitory.CreateAsync(dormitory, _unitOfWork, ct);

                if (existing is not null)
                {
                    await _repository.User.DeleteAsync(existing.Id, _unitOfWork, ct);
                }

                if (hasManager)
                {
                    var user = await _repository.User.CreateAsync(new User
                    {
                        Id = Guid.NewGuid(),
                        Role = UserRole.DormitoryManager,
                        FirstName = firstName,
                        LastName = lastName,
                        Email = address
                    }, _unitOfWork, ct);
                    await _repository.DormitoryMembership.CreateAsync(new DormitoryMembership
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        DormitoryId = dormitory.Id,
                        Status = MembershipStatus.Approved
                    }, _unitOfWork, ct);
                    await _repository.VerificationToken.CreateAsync(new VerificationToken
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Purpose = VerificationPurpose.Invitation,
                        TokenHash = TokenHasher.Hash(token),
                        ExpiresAt = DateTime.UtcNow.Add(InvitationLifetime)
                    }, _unitOfWork, ct);
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_dormitories_district_id_name"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu ilçede aynı adla kayıtlı bir yurt var.", ErrorCodes.DormitoryNameInUse);
            }
            catch (SqlException ex) when (ex.Number is 547 && ex.Message.Contains("fk_dormitories_district"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new BadRequestException("Seçtiğiniz ilçe bulunamadı. Lütfen ilçeyi yeniden seçin.", ErrorCodes.DistrictNotFound);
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

            _logger.DormitoryCreated(dormitory.Id);

            if (hasManager)
            {
                try
                {
                    await _mailClient.SendManagerInvitationAsync(address, firstName, request.Name.Trim(), token);
                }
                catch (Exception ex)
                {
                    throw new BadGatewayException("Yurt kaydedildi ancak davet e-postası gönderilemedi. Yurdun ayrıntılarından daveti yeniden gönderin.", ErrorCodes.EmailNotSent, ex);
                }
            }

            return _mapper.Map<DormitoryResponseDto>(await _repository.Dormitory.GetByIdAsync(dormitory.Id, ct));
        }


        /// <inheritdoc />
        public async Task<DormitoryResponseDto> UpdateAsync(Guid id, UpdateDormitoryRequestDto request, CancellationToken ct = default)
        {
            var dormitory = await _repository.Dormitory.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            dormitory.DistrictId = request.DistrictId!.Value;
            dormitory.Name = request.Name.Trim();
            dormitory.Address = request.Address.Trim();
            dormitory.CardPrefix = request.CardPrefix;
            dormitory.Status = request.Status!.Value;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Dormitory.UpdateAsync(dormitory, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_dormitories_district_id_name"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu ilçede aynı adla kayıtlı bir yurt var.", ErrorCodes.DormitoryNameInUse);
            }
            catch (SqlException ex) when (ex.Number is 547 && ex.Message.Contains("fk_dormitories_district"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new BadRequestException("Seçtiğiniz ilçe bulunamadı. Lütfen ilçeyi yeniden seçin.", ErrorCodes.DistrictNotFound);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.DormitoryUpdated(id);
            return _mapper.Map<DormitoryResponseDto>(await _repository.Dormitory.GetByIdAsync(id, ct));
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var dormitory = await _repository.Dormitory.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yurt bulunamadı.", ErrorCodes.DormitoryNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                // The manager counts as a member too and has nothing left to manage.
                if (dormitory.Manager is not null)
                {
                    await _repository.User.DeleteAsync(dormitory.Manager.Id, _unitOfWork, ct);
                }

                await _repository.Dormitory.DeleteAsync(id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 51000 && ex.Message.Contains("chk_dormitories_has_members"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu yurtta kayıtlı öğrenci veya görevli var. Yurdu silmek yerine durumunu pasif yapabilirsiniz.", ErrorCodes.DormitoryHasMembers);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.DormitoryDeleted(id);
        }


        /// <inheritdoc />
        public async Task<DormitoryResponseDto> InviteManagerAsync(Guid id, InviteManagerRequestDto request, CancellationToken ct = default)
        {
            var dormitory = await _repository.Dormitory.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            var address = request.Email.Trim().ToLowerInvariant();

            // Only a student who has never verified the address gives way to the invitation.
            var existing = await _repository.User.GetByEmailAsync(address, ct);
            if (existing is not null and not { IsEmailVerified: false, Role: UserRole.Student })
            {
                throw new ConflictException("Bu e-posta adresiyle açılmış bir hesap var. Lütfen başka bir adres girin.", ErrorCodes.EmailInUse);
            }

            var token = TokenHasher.CreateToken();
            User user;
            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (existing is not null)
                {
                    await _repository.User.DeleteAsync(existing.Id, _unitOfWork, ct);
                }

                if (dormitory.Manager is not null)
                {
                    await _repository.User.DeleteAsync(dormitory.Manager.Id, _unitOfWork, ct);
                }

                user = await _repository.User.CreateAsync(new User
                {
                    Id = Guid.NewGuid(),
                    Role = UserRole.DormitoryManager,
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    Email = address
                }, _unitOfWork, ct);
                await _repository.DormitoryMembership.CreateAsync(new DormitoryMembership
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    DormitoryId = id,
                    Status = MembershipStatus.Approved
                }, _unitOfWork, ct);
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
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

            _logger.ManagerInvited(user.Id, id);

            try
            {
                await _mailClient.SendManagerInvitationAsync(address, request.FirstName.Trim(), dormitory.Name, token);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("Yönetici eklendi ancak davet e-postası gönderilemedi. Daveti yeniden gönderin.", ErrorCodes.EmailNotSent, ex);
            }

            return _mapper.Map<DormitoryResponseDto>(await _repository.Dormitory.GetByIdAsync(id, ct));
        }


        /// <inheritdoc />
        public async Task ResendInvitationAsync(Guid id, CancellationToken ct = default)
        {
            var dormitory = await _repository.Dormitory.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            var manager = dormitory.Manager
                ?? throw new NotFoundException("Bu yurdun yöneticisi bulunmuyor.", ErrorCodes.UserNotFound);
            if (manager.HasJoined)
            {
                throw new ConflictException("Yönetici daveti zaten kabul etti.", ErrorCodes.InvitationAlreadyAccepted);
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = manager.Id,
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

            _logger.ManagerInvitationRenewed(manager.Id, id);

            try
            {
                await _mailClient.SendManagerInvitationAsync(manager.Email, manager.FirstName, dormitory.Name, token);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
            }
        }


        /// <inheritdoc />
        public async Task<List<LookupResponseDto>> GetLookupsAsync(Guid districtId, CancellationToken ct = default)
        {
            var dormitories = await _repository.Dormitory.GetLookupsAsync(districtId, ct)
                ?? [];

            _logger.DormitoryLookupsRead(dormitories.Count, districtId);
            return _mapper.Map<List<LookupResponseDto>>(dormitories);
        }
    }
}
