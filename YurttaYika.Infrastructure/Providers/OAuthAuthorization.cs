namespace YurttaYika.Infrastructure.Providers;

/// <summary>
/// A sign-in that was started and not finished yet.
/// </summary>
/// <param name="Provider">The name of the provider that started it.</param>
/// <param name="Url">The provider page to redirect the browser to.</param>
/// <param name="State">The value the provider sends back with the code.</param>
/// <param name="CodeVerifier">The PKCE secret; it must never appear in an address.</param>
public sealed record OAuthAuthorization(string Provider, string Url, string State, string CodeVerifier);
