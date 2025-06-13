using System.Text.Json;
using Microsoft.Extensions.Options;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Providers;

public sealed class GoogleOAuthProvider : OAuthProviderBase
{
    private readonly GoogleOAuthSettings _settings;


    public GoogleOAuthProvider(HttpClient httpClient, TimeProvider timeProvider, IOptions<GoogleOAuthSettings> settings)
        : base(httpClient, timeProvider)
    {
        _settings = settings.Value;
    }


    /// <inheritdoc />
    public override string Name => "google";


    /// <inheritdoc />
    protected override string AuthorizationEndpoint => "https://accounts.google.com/o/oauth2/v2/auth";


    /// <inheritdoc />
    protected override string TokenEndpoint => "https://oauth2.googleapis.com/token";


    /// <inheritdoc />
    protected override string ClientId => _settings.ClientId;


    /// <inheritdoc />
    protected override string ClientSecret => _settings.ClientSecret;


    /// <inheritdoc />
    protected override string RedirectUri => _settings.RedirectUri;


    /// <inheritdoc />
    protected override bool IsValidIssuer(JsonElement claims)
        => GetText(claims, "iss") is "https://accounts.google.com" or "accounts.google.com";


    /// <inheritdoc />
    protected override bool IsEmailVerified(JsonElement claims)
        => GetFlag(claims, "email_verified");
}
