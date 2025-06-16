using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Service.Abstract
{
    /// <summary>
    /// Registration, sign-in and the links sent by e-mail.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Returns the external providers that are configured and the page that opens after signing in.
        /// </summary>
        /// <param name="returnUrl">An address of this site, or <c>null</c> for the page of the role.</param>
        SignInPageResponseDto GetSignInPage(string? returnUrl);

        /// <summary>
        /// Checks the password and returns the values the session cookie needs.
        /// </summary>
        /// <remarks>After ten wrong passwords the address has to wait for 15 minutes.</remarks>
        Task<SessionResponseDto> LogInEmailAsync(LogInRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the current values of an open session, or <c>null</c> when it is no longer valid.
        /// </summary>
        Task<SessionResponseDto?> GetSessionAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Creates a student account with a dormitory application and sends the verification link.
        /// </summary>
        /// <remarks>
        /// Nothing tells the caller that the address already has a verified account. An account that was never verified is
        /// replaced, because someone else may have opened it with this address.
        /// </remarks>
        Task RegisterAsync(RegisterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sends a new verification link if the address has an account waiting for it.
        /// </summary>
        Task ResendVerificationEmailAsync(ResendVerificationRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Verifies the e-mail address of the account the link belongs to.
        /// </summary>
        Task VerifyEmailAsync(VerifyEmailRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sends a password link if the address has an account.
        /// </summary>
        Task ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sets a new password with a link and ends the open sessions.
        /// </summary>
        Task ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Sets the first password of an invited manager or attendant and verifies the address.
        /// </summary>
        Task AcceptInvitationAsync(ResetPasswordRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Starts a sign-in with Google or Microsoft.
        /// </summary>
        /// <remarks>The caller keeps the state in a cookie, so only the same browser can finish the sign-in.</remarks>
        OAuthUrlResponseDto GetOAuthUrl(ExternalProvider provider);

        /// <summary>
        /// Finishes a sign-in with Google or Microsoft; opens a student account on the first visit.
        /// </summary>
        /// <remarks>An address the provider does not guarantee is verified with our own link before the first sign-in.</remarks>
        /// <param name="expectedState">The state kept in the cookie.</param>
        Task<SessionResponseDto> LogInOAuthAsync(ExternalProvider provider, string? code, string? state, string? expectedState, CancellationToken ct = default);

        /// <summary>
        /// Changes the password.
        /// </summary>
        Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request, CancellationToken ct = default);
    }
}
