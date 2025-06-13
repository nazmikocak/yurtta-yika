namespace YurttaYika.Infrastructure.Providers;

/// <summary>
/// Signs users in with an external account through the authorization code flow with PKCE.
/// </summary>
public interface IOAuthProvider
{
    /// <summary>
    /// The lowercase name of the provider, for example <c>google</c>.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Starts a sign-in with a new state and PKCE verifier.
    /// </summary>
    /// <remarks>
    /// The caller keeps the result in a short-lived, protected cookie before it redirects. Without that cookie an
    /// attacker could make someone else finish a sign-in the attacker started.
    /// </remarks>
    OAuthAuthorization CreateAuthorization();

    /// <summary>
    /// Finishes a sign-in: checks the state, exchanges the code and reads the user from the id token.
    /// </summary>
    /// <param name="code">The code in the callback address.</param>
    /// <param name="returnedState">The state in the callback address.</param>
    /// <param name="authorization">The sign-in kept in the cookie of the same browser.</param>
    /// <exception cref="OAuthException">The state does not match, or the provider refused or did not answer.</exception>
    Task<OAuthUserInfo> GetUserInfoAsync(
        string code,
        string returnedState,
        OAuthAuthorization authorization,
        CancellationToken ct = default);
}
