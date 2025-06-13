using System.Text.Json;
using Microsoft.Extensions.Options;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Providers;

public sealed class MicrosoftOAuthProvider : OAuthProviderBase
{
    private const string Authority = "https://login.microsoftonline.com";

    private readonly MicrosoftOAuthSettings _settings;


    public MicrosoftOAuthProvider(HttpClient httpClient, TimeProvider timeProvider, IOptions<MicrosoftOAuthSettings> settings)
        : base(httpClient, timeProvider)
    {
        _settings = settings.Value;
    }


    /// <inheritdoc />
    public override string Name => "microsoft";


    /// <inheritdoc />
    protected override string AuthorizationEndpoint => $"{Authority}/{_settings.TenantId}/oauth2/v2.0/authorize";


    /// <inheritdoc />
    protected override string TokenEndpoint => $"{Authority}/{_settings.TenantId}/oauth2/v2.0/token";


    /// <inheritdoc />
    protected override string ClientId => _settings.ClientId;


    /// <inheritdoc />
    protected override string ClientSecret => _settings.ClientSecret;


    /// <inheritdoc />
    protected override string RedirectUri => _settings.RedirectUri;


    /// <inheritdoc />
    protected override bool IsValidIssuer(JsonElement claims)
    {
        // The issuer names the tenant of the user, not the "common" address the sign-in started from.
        return GetText(claims, "tid") is { } tenantId
            && string.Equals(GetText(claims, "iss"), $"{Authority}/{tenantId}/v2.0", StringComparison.OrdinalIgnoreCase);
    }


    /// <inheritdoc />
    protected override bool IsEmailVerified(JsonElement claims)
    {
        // An administrator can write any address on a work account. Only this optional claim says that the domain was
        // verified; it must be added to the id token in the app registration.
        return GetFlag(claims, "xms_edov");
    }
}
