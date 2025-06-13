using System.Buffers.Text;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace YurttaYika.Infrastructure.Providers;

/// <summary>
/// The authorization code flow with PKCE that all providers share.
/// </summary>
public abstract class OAuthProviderBase : IOAuthProvider
{
    private readonly HttpClient _httpClient;
    private readonly TimeProvider _timeProvider;


    protected OAuthProviderBase(HttpClient httpClient, TimeProvider timeProvider)
    {
        _httpClient = httpClient;
        _timeProvider = timeProvider;
    }


    /// <inheritdoc />
    public abstract string Name { get; }


    /// <summary>
    /// The page of the provider where the user signs in.
    /// </summary>
    protected abstract string AuthorizationEndpoint { get; }


    /// <summary>
    /// The address that exchanges a code for tokens.
    /// </summary>
    protected abstract string TokenEndpoint { get; }


    /// <summary>
    /// The identifier of this application at the provider.
    /// </summary>
    protected abstract string ClientId { get; }


    /// <summary>
    /// The secret of this application at the provider.
    /// </summary>
    protected abstract string ClientSecret { get; }


    /// <summary>
    /// The callback address registered at the provider.
    /// </summary>
    protected abstract string RedirectUri { get; }


    /// <summary>
    /// Checks that the id token was issued by this provider.
    /// </summary>
    protected abstract bool IsValidIssuer(JsonElement claims);


    /// <summary>
    /// Reads whether the provider guarantees the e-mail address.
    /// </summary>
    protected abstract bool IsEmailVerified(JsonElement claims);


    /// <inheritdoc />
    public OAuthAuthorization CreateAuthorization()
    {
        var state = CreateSecret();
        var codeVerifier = CreateSecret();
        var codeChallenge = Base64Url.EncodeToString(SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier)));

        var query = new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["redirect_uri"] = RedirectUri,
            ["response_type"] = "code",
            ["scope"] = "openid profile email",
            ["state"] = state,
            ["code_challenge"] = codeChallenge,
            ["code_challenge_method"] = "S256",
            ["prompt"] = "select_account"
        };
        var queryString = string.Join('&', query.Select(pair => $"{pair.Key}={Uri.EscapeDataString(pair.Value)}"));

        return new OAuthAuthorization(Name, $"{AuthorizationEndpoint}?{queryString}", state, codeVerifier);
    }


    /// <inheritdoc />
    public async Task<OAuthUserInfo> GetUserInfoAsync(
        string code,
        string returnedState,
        OAuthAuthorization authorization,
        CancellationToken ct = default)
    {
        if (!authorization.Provider.Equals(Name, StringComparison.Ordinal) || !IsSameState(returnedState, authorization.State))
        {
            throw new OAuthException("The callback does not belong to the sign-in started in this browser.");
        }

        var claims = await GetClaimsAsync(code, authorization.CodeVerifier, ct);
        var email = GetText(claims, "email");

        return new OAuthUserInfo
        {
            Provider = Name,
            ProviderUserId = GetText(claims, "sub") ?? throw new OAuthException("The id token has no user identifier."),
            Email = email?.Trim().ToLowerInvariant(),
            IsEmailVerified = email is not null && IsEmailVerified(claims),
            FirstName = GetText(claims, "given_name"),
            LastName = GetText(claims, "family_name"),
            FullName = GetText(claims, "name")
        };
    }


    /// <summary>
    /// Returns a claim as text, or <c>null</c> when it is missing or empty.
    /// </summary>
    protected static string? GetText(JsonElement claims, string name)
    {
        var text = claims.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.String
            ? value.GetString()
            : null;

        return string.IsNullOrWhiteSpace(text) ? null : text;
    }


    /// <summary>
    /// Reads a claim that providers send as a boolean, a number or text.
    /// </summary>
    protected static bool GetFlag(JsonElement claims, string name)
    {
        return claims.TryGetProperty(name, out var value) && value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.Number => value.GetRawText().Equals("1", StringComparison.Ordinal),
            JsonValueKind.String => value.GetString() is "1" or "true" or "True",
            _ => false
        };
    }


    private async Task<JsonElement> GetClaimsAsync(string code, string codeVerifier, CancellationToken ct)
    {
        var form = new Dictionary<string, string>
        {
            ["client_id"] = ClientId,
            ["client_secret"] = ClientSecret,
            ["code"] = code,
            ["code_verifier"] = codeVerifier,
            ["redirect_uri"] = RedirectUri,
            ["grant_type"] = "authorization_code"
        };

        JsonElement claims;
        try
        {
            using var content = new FormUrlEncodedContent(form);
            using var response = await _httpClient.PostAsync(TokenEndpoint, content, ct);
            response.EnsureSuccessStatusCode();

            var token = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            claims = ReadIdToken(token.GetProperty("id_token").GetString()!);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            throw new OAuthException($"The {Name} token endpoint refused the code or could not be read.", ex);
        }

        if (!IsForThisApplication(claims))
        {
            throw new OAuthException($"The {Name} id token has a wrong issuer or audience, or has expired.");
        }

        return claims;
    }


    private bool IsForThisApplication(JsonElement claims)
    {
        return string.Equals(GetText(claims, "aud"), ClientId, StringComparison.Ordinal)
            && IsValidIssuer(claims)
            && claims.TryGetProperty("exp", out var expiry)
            && expiry.ValueKind is JsonValueKind.Number
            && expiry.TryGetInt64(out var seconds)
            && seconds > _timeProvider.GetUtcNow().ToUnixTimeSeconds();
    }


    private static JsonElement ReadIdToken(string idToken)
    {
        // The token comes straight from the provider over TLS, so OpenID Connect does not require its signature to be
        // checked. A token that arrives any other way must never be read like this.
        using var document = JsonDocument.Parse(Base64Url.DecodeFromChars(idToken.Split('.')[1]));
        return document.RootElement.Clone();
    }


    private static bool IsSameState(string returnedState, string expectedState)
        => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(returnedState), Encoding.UTF8.GetBytes(expectedState));


    private static string CreateSecret()
        => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
}
