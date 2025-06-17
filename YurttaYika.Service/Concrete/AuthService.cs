using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Logs;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Providers;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Infrastructure.Utilities;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class AuthService : IAuthService
    {
        private const int SignInFailureLimit = 10;

        private static readonly TimeSpan SignInFailureWindow = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan EmailInterval = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan VerificationLinkLifetime = TimeSpan.FromHours(24);
        private static readonly TimeSpan PasswordLinkLifetime = TimeSpan.FromMinutes(30);

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly IPasswordHasher _passwordHasher;
        private readonly INationalIdHasher _nationalIdHasher;
        private readonly Func<ExternalProvider, IOAuthProvider> _oAuthProviderFactory;
        private readonly IMailClient _mailClient;
        private readonly GoogleOAuthSettings _googleSettings;
        private readonly MicrosoftOAuthSettings _microsoftSettings;
        private readonly ILogger<AuthService> _logger;


        public AuthService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheProvider cache,
            IPasswordHasher passwordHasher,
            INationalIdHasher nationalIdHasher,
            Func<ExternalProvider, IOAuthProvider> oAuthProviderFactory,
            IMailClient mailClient,
            IOptions<GoogleOAuthSettings> googleSettings,
            IOptions<MicrosoftOAuthSettings> microsoftSettings,
            ILogger<AuthService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _passwordHasher = passwordHasher;
            _nationalIdHasher = nationalIdHasher;
            _oAuthProviderFactory = oAuthProviderFactory;
            _mailClient = mailClient;
            _googleSettings = googleSettings.Value;
            _microsoftSettings = microsoftSettings.Value;
            _logger = logger;
        }


        /// <inheritdoc />
        public SignInPageResponseDto GetSignInPage(string? returnUrl)
        {
            var providers = new List<ExternalProvider>();
            if (_googleSettings.ClientId.Length > 0)
            {
                providers.Add(ExternalProvider.Google);
            }

            if (_microsoftSettings.ClientId.Length > 0)
            {
                providers.Add(ExternalProvider.Microsoft);
            }

            _logger.SignInPageRead();
            return new SignInPageResponseDto { Providers = providers, ReturnUrl = returnUrl ?? "/panel" };
        }


        /// <inheritdoc />
        public async Task<SessionResponseDto> LogInEmailAsync(LogInRequestDto request, CancellationToken ct = default)
        {
            var address = request.Email.Trim().ToLowerInvariant();
            var failuresKey = $"auth:failures:{address}";
            var failures = int.Parse(_cache.Get<string>(failuresKey) ?? "0");
            if (failures >= SignInFailureLimit)
            {
                throw new TooManyRequestsException("Çok fazla hatalı deneme yapıldı. Lütfen 15 dakika sonra yeniden deneyin veya şifrenizi yenileyin.", ErrorCodes.TooManyRequests);
            }

            var user = await _repository.User.GetByEmailAsync(address, ct);
            if (!_passwordHasher.VerifyPassword(request.Password, user?.PasswordHash))
            {
                _cache.Set(failuresKey, (failures + 1).ToString(), SignInFailureWindow);
                if (user is not null)
                {
                    _logger.LoginFailed(user.Id);
                }

                throw new BadRequestException("E-posta adresi veya şifre hatalı.", ErrorCodes.InvalidCredentials);
            }

            if (!user!.IsEmailVerified)
            {
                throw new ForbiddenException("Giriş yapmak için önce e-posta adresinizi doğrulayın.", ErrorCodes.EmailNotVerified);
            }

            if (!user.IsActive)
            {
                throw new ForbiddenException("Hesabınız kapatılmış. Lütfen yurt yönetiminizle görüşün.", ErrorCodes.AccountPassive);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.UpdateLastLoginAsync(user.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove(failuresKey);

            _logger.LoginSucceeded(user.Id);
            return _mapper.Map<SessionResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<SessionResponseDto?> GetSessionAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);

            _logger.SessionRead(userId);
            return user is { IsActive: true } ? _mapper.Map<SessionResponseDto>(user) : null;
        }


        /// <inheritdoc />
        public async Task RegisterAsync(RegisterRequestDto request, CancellationToken ct = default)
        {
            if (!NationalIdValidator.IsValid(request.NationalId))
            {
                throw new BadRequestException("Geçerli bir T.C. kimlik numarası girin.", ErrorCodes.InvalidNationalId);
            }

            var address = request.Email.Trim().ToLowerInvariant();
            var sentKey = $"auth:sent:{VerificationPurpose.EmailVerification}:{address}";
            if (_cache.Get<string>(sentKey) is not null)
            {
                throw new TooManyRequestsException("Yeni bir e-posta istemek için lütfen bir dakika bekleyin.", ErrorCodes.TooManyRequests);
            }

            var existing = await _repository.User.GetByEmailAsync(address, ct);
            // An invited manager or attendant is not verified either; a stranger must not remove that account.
            var replaced = existing is { IsEmailVerified: false, Role: UserRole.Student } ? existing : null;

            // These run before the address is looked at, so neither the answer nor its time tells whether it is registered.
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            var nationalIdHash = _nationalIdHasher.Hash(request.NationalId);
            if (await _repository.User.ExistsByNationalIdHashAsync(nationalIdHash, replaced?.Id, ct))
            {
                throw new ConflictException("Bu T.C. kimlik numarasıyla açılmış bir hesap var. Giriş yapmayı veya şifrenizi yenilemeyi deneyin.", ErrorCodes.NationalIdInUse);
            }

            if (existing is not null && replaced is null)
            {
                _cache.Set(sentKey, address, EmailInterval);
                return;
            }

            var token = TokenHasher.CreateToken();
            User user;
            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (replaced is not null)
                {
                    await _repository.User.DeleteAsync(replaced.Id, _unitOfWork, ct);
                }

                user = await _repository.User.CreateAsync(new User
                {
                    Id = Guid.NewGuid(),
                    Role = UserRole.Student,
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    Email = address,
                    PasswordHash = passwordHash,
                    NationalIdHash = nationalIdHash,
                    NationalIdLastTwo = _nationalIdHasher.GetLastDigits(request.NationalId)
                }, _unitOfWork, ct);
                await _repository.DormitoryMembership.CreateAsync(new DormitoryMembership
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    DormitoryId = request.DormitoryId!.Value,
                    Status = MembershipStatus.Pending,
                    RoomNumber = request.RoomNumber.Trim()
                }, _unitOfWork, ct);

                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Purpose = VerificationPurpose.EmailVerification,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(VerificationLinkLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_email"))
            {
                // The same form was sent twice at once; the other request sends the link.
                await _unitOfWork.RollbackAsync(ct);
                // The exception is left out because it carries the e-mail address.
                _logger.RegistrationSkipped();
                return;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_national_id_hash"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu T.C. kimlik numarasıyla açılmış bir hesap var. Giriş yapmayı veya şifrenizi yenilemeyi deneyin.", ErrorCodes.NationalIdInUse);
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

            _logger.UserRegistered(user.Id);

            // The account stays when this fails; sending the form again replaces it because it is not verified yet.
            try
            {
                await _mailClient.SendMailVerificationAsync(address, request.FirstName.Trim(), token);
            }
            catch (Exception ex)
            {
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
            }

            _cache.Set(sentKey, address, EmailInterval);
        }


        /// <inheritdoc />
        public async Task ResendVerificationEmailAsync(ResendVerificationRequestDto request, CancellationToken ct = default)
        {
            var address = request.Email.Trim().ToLowerInvariant();
            var sentKey = $"auth:sent:{VerificationPurpose.EmailVerification}:{address}";
            if (_cache.Get<string>(sentKey) is not null)
            {
                throw new TooManyRequestsException("Yeni bir e-posta istemek için lütfen bir dakika bekleyin.", ErrorCodes.TooManyRequests);
            }

            _cache.Set(sentKey, address, EmailInterval);

            var user = await _repository.User.GetByEmailAsync(address, ct);
            if (user is not { IsEmailVerified: false })
            {
                return;
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Purpose = VerificationPurpose.EmailVerification,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(VerificationLinkLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.VerificationLinkCreated(user.Id);

            try
            {
                await _mailClient.SendMailVerificationAsync(user.Email, user.FirstName, token);
            }
            catch (Exception ex)
            {
                _cache.Remove(sentKey);
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
            }
        }


        /// <inheritdoc />
        public async Task VerifyEmailAsync(VerifyEmailRequestDto request, CancellationToken ct = default)
        {
            User user;
            await _unitOfWork.BeginAsync(ct);
            try
            {
                var token = await _repository.VerificationToken.UseAsync(TokenHasher.Hash(request.Token), VerificationPurpose.EmailVerification, _unitOfWork, ct)
                    ?? throw new BadRequestException("Bağlantının süresi dolmuş veya bağlantı daha önce kullanılmış.", ErrorCodes.InvalidLink);
                user = await _repository.User.VerifyEmailAsync(token.UserId, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.EmailVerified(user.Id);
        }


        /// <inheritdoc />
        public async Task ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken ct = default)
        {
            var address = request.Email.Trim().ToLowerInvariant();
            var sentKey = $"auth:sent:{VerificationPurpose.PasswordReset}:{address}";
            if (_cache.Get<string>(sentKey) is not null)
            {
                throw new TooManyRequestsException("Yeni bir e-posta istemek için lütfen bir dakika bekleyin.", ErrorCodes.TooManyRequests);
            }

            _cache.Set(sentKey, address, EmailInterval);

            var user = await _repository.User.GetByEmailAsync(address, ct);
            if (user is not { IsActive: true })
            {
                return;
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.VerificationToken.CreateAsync(new VerificationToken
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Purpose = VerificationPurpose.PasswordReset,
                    TokenHash = TokenHasher.Hash(token),
                    ExpiresAt = DateTime.UtcNow.Add(PasswordLinkLifetime)
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.PasswordResetLinkCreated(user.Id);

            try
            {
                await _mailClient.SendPasswordResetAsync(user.Email, user.FirstName, token);
            }
            catch (Exception ex)
            {
                _cache.Remove(sentKey);
                throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
            }
        }


        /// <inheritdoc />
        public async Task ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken ct = default)
        {
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            User user;
            await _unitOfWork.BeginAsync(ct);
            try
            {
                var token = await _repository.VerificationToken.UseAsync(TokenHasher.Hash(request.Token), VerificationPurpose.PasswordReset, _unitOfWork, ct)
                    ?? throw new BadRequestException("Bağlantının süresi dolmuş veya bağlantı daha önce kullanılmış.", ErrorCodes.InvalidLink);
                await _repository.User.UpdatePasswordAsync(token.UserId, passwordHash, _unitOfWork, ct);

                // Opening the link also proves that the address belongs to the user.
                user = await _repository.User.VerifyEmailAsync(token.UserId, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _cache.Remove($"auth:failures:{user.Email}");
            _logger.PasswordReset(user.Id);
        }


        /// <inheritdoc />
        public async Task AcceptInvitationAsync(ResetPasswordRequestDto request, CancellationToken ct = default)
        {
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            User user;
            await _unitOfWork.BeginAsync(ct);
            try
            {
                var token = await _repository.VerificationToken.UseAsync(TokenHasher.Hash(request.Token), VerificationPurpose.Invitation, _unitOfWork, ct)
                    ?? throw new BadRequestException("Davetin süresi dolmuş veya davet daha önce kullanılmış.", ErrorCodes.InvalidLink);
                await _repository.User.UpdatePasswordAsync(token.UserId, passwordHash, _unitOfWork, ct);
                user = await _repository.User.VerifyEmailAsync(token.UserId, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.InvitationAccepted(user.Id);
        }


        /// <inheritdoc />
        public OAuthUrlResponseDto GetOAuthUrl(ExternalProvider provider)
        {
            var state = OAuthStateGenerator.Generate();

            var authorization = new OAuthUrlResponseDto { Url = _oAuthProviderFactory(provider).GetAuthorizationUrl(state), State = state };

            _logger.AuthorizationUrlRead(provider);
            return authorization;
        }


        /// <inheritdoc />
        public async Task<SessionResponseDto> LogInOAuthAsync(ExternalProvider provider, string? code, string? state, string? expectedState, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state) || !state.Equals(expectedState, StringComparison.Ordinal))
            {
                throw new BadRequestException($"{provider} ile giriş tamamlanamadı. Lütfen yeniden deneyin.", ErrorCodes.ExternalSignInFailed);
            }

            OAuthUserInfo info;
            try
            {
                info = await _oAuthProviderFactory(provider).GetUserInfoAsync(code, ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                throw new BadGatewayException($"{provider} ile giriş tamamlanamadı. Lütfen yeniden deneyin.", ErrorCodes.ExternalSignInFailed, ex);
            }

            var address = info.Email.Trim().ToLowerInvariant();
            var user = await _repository.User.GetByExternalLoginAsync(provider, info.ProviderUserId, ct);
            var isLinked = user is not null;
            user ??= await _repository.User.GetByEmailAsync(address, ct);

            if (!isLinked && user is not null && !info.IsEmailVerified)
            {
                throw new ConflictException($"{provider} hesabınız bağlanamadı. Lütfen e-posta adresiniz ve şifrenizle giriş yapın.", ErrorCodes.ExternalSignInFailed);
            }

            if (user is { IsActive: false })
            {
                throw new ForbiddenException("Hesabınız kapatılmış. Lütfen yurt yönetiminizle görüşün.", ErrorCodes.AccountPassive);
            }

            if (!isLinked && user is { IsEmailVerified: false } && user.Role is not UserRole.Student)
            {
                throw new ConflictException("Önce davet e-postanızdaki bağlantıyı açıp şifrenizi belirleyin.", ErrorCodes.EmailNotVerified);
            }

            var token = TokenHasher.CreateToken();
            await _unitOfWork.BeginAsync(ct);
            try
            {
                // Someone else may have opened the unverified account with this address, so it is not linked but replaced.
                if (!isLinked && user is { IsEmailVerified: false })
                {
                    await _repository.User.DeleteAsync(user.Id, _unitOfWork, ct);
                    user = null;
                }

                if (user is null)
                {
                    var names = (info.FullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    user = await _repository.User.CreateAsync(new User
                    {
                        Id = Guid.NewGuid(),
                        Role = UserRole.Student,
                        FirstName = names.Length > 1 ? string.Join(' ', names[..^1]) : names.FirstOrDefault() ?? string.Empty,
                        LastName = names.Length > 1 ? names[^1] : string.Empty,
                        Email = address,
                        IsEmailVerified = info.IsEmailVerified
                    }, _unitOfWork, ct);
                }

                if (!user.IsEmailVerified)
                {
                    await _repository.VerificationToken.CreateAsync(new VerificationToken
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Purpose = VerificationPurpose.EmailVerification,
                        TokenHash = TokenHasher.Hash(token),
                        ExpiresAt = DateTime.UtcNow.Add(VerificationLinkLifetime)
                    }, _unitOfWork, ct);
                }

                if (!isLinked)
                {
                    await _repository.ExternalLogin.CreateAsync(new ExternalLogin
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Provider = provider,
                        ProviderUserId = info.ProviderUserId
                    }, _unitOfWork, ct);
                }

                if (user.IsEmailVerified)
                {
                    await _repository.User.UpdateLastLoginAsync(user.Id, _unitOfWork, ct);
                }

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                // The address is linked to another account of the same provider, or two sign-ins ran at once.
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException($"{provider} hesabınız bağlanamadı. Lütfen e-posta adresiniz ve şifrenizle giriş yapın.", ErrorCodes.ExternalSignInFailed);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            if (!user.IsEmailVerified)
            {
                _logger.VerificationLinkCreated(user.Id);

                try
                {
                    await _mailClient.SendMailVerificationAsync(user.Email, user.FirstName, token);
                }
                catch (Exception ex)
                {
                    throw new BadGatewayException("E-posta gönderilemedi. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.EmailNotSent, ex);
                }

                throw new ForbiddenException($"E-posta adresinizi doğrulamanız için {address} adresine bir bağlantı gönderdik.", ErrorCodes.EmailNotVerified);
            }

            _logger.ExternalLoginSucceeded(user.Id, provider);
            return _mapper.Map<SessionResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.NotFound);
            if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            {
                throw new BadRequestException("Mevcut şifreniz hatalı.", ErrorCodes.WrongCurrentPassword);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.UpdatePasswordAsync(userId, _passwordHasher.HashPassword(request.NewPassword), _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.PasswordChanged(userId);
        }
    }
}
