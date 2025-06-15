using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Infrastructure.Providers
{
    /// <summary>
    /// Signs users in with an external account.
    /// </summary>
    public interface IOAuthProvider
    {
        /// <summary>
        /// Returns the provider page to redirect the browser to.
        /// </summary>
        /// <param name="state">The random value the provider sends back with the code.</param>
        string GetAuthorizationUrl(string state);

        /// <summary>
        /// Exchanges the code of the callback address and reads the user.
        /// </summary>
        /// <exception cref="HttpRequestException">The provider refused the code or did not answer.</exception>
        Task<OAuthUserInfo> GetUserInfoAsync(string code, CancellationToken ct = default);
    }
}
