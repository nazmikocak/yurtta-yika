using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Providers
{
    public sealed class MicrosoftOAuthProvider : IOAuthProvider
    {
        private readonly MicrosoftOAuthSettings _settings;
        private readonly string _redirectUri;
        private readonly HttpClient _httpClient;


        public MicrosoftOAuthProvider(IOptions<MicrosoftOAuthSettings> settings, IOptions<AppSettings> appSettings, HttpClient httpClient)
        {
            _settings = settings.Value;
            _redirectUri = $"{appSettings.Value.BaseUrl}{_settings.RedirectUri}";
            _httpClient = httpClient;
        }


        /// <inheritdoc />
        public string GetAuthorizationUrl(string state)
        {
            var query = new Dictionary<string, string>
            {
                ["client_id"] = _settings.ClientId,
                ["redirect_uri"] = _redirectUri,
                ["response_type"] = "code",
                ["scope"] = "openid profile email User.Read",
                ["state"] = state,
                ["response_mode"] = "query"
            };
            var queryString = string.Join('&', query.Select(pair => $"{pair.Key}={Uri.EscapeDataString(pair.Value)}"));

            return $"https://login.microsoftonline.com/{_settings.TenantId}/oauth2/v2.0/authorize?{queryString}";
        }


        /// <inheritdoc />
        public async Task<OAuthUserInfo> GetUserInfoAsync(string code, CancellationToken ct = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await ExchangeCodeForTokenAsync(code, ct));

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

            var email = json.TryGetProperty("mail", out var mail) && mail.ValueKind is JsonValueKind.String
                ? mail.GetString()!
                : json.GetProperty("userPrincipalName").GetString()!;

            return new OAuthUserInfo
            {
                Provider = ExternalProvider.Microsoft,
                ProviderUserId = json.GetProperty("id").GetString()!,
                Email = email,
                // The administrator of a work account can write any address here, so it proves nothing.
                IsEmailVerified = false,
                FullName = json.TryGetProperty("displayName", out var name) ? name.GetString() : null
            };
        }


        private async Task<string> ExchangeCodeForTokenAsync(string code, CancellationToken ct)
        {
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret,
                ["code"] = code,
                ["redirect_uri"] = _redirectUri,
                ["grant_type"] = "authorization_code"
            });

            using var response = await _httpClient.PostAsync($"https://login.microsoftonline.com/{_settings.TenantId}/oauth2/v2.0/token", content, ct);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

            return json.GetProperty("access_token").GetString()!;
        }
    }
}
