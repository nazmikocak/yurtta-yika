using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Providers
{
    public sealed class GoogleOAuthProvider : IOAuthProvider
    {
        private readonly GoogleOAuthSettings _settings;
        private readonly string _redirectUri;
        private readonly HttpClient _httpClient;


        public GoogleOAuthProvider(IOptions<GoogleOAuthSettings> settings, IOptions<AppSettings> appSettings, HttpClient httpClient)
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
                ["scope"] = "openid profile email",
                ["state"] = state,
                ["prompt"] = "select_account"
            };
            var queryString = string.Join('&', query.Select(pair => $"{pair.Key}={Uri.EscapeDataString(pair.Value)}"));

            return $"https://accounts.google.com/o/oauth2/v2/auth?{queryString}";
        }


        /// <inheritdoc />
        public async Task<OAuthUserInfo> GetUserInfoAsync(string code, CancellationToken ct = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v3/userinfo");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await ExchangeCodeForTokenAsync(code, ct));

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

            return new OAuthUserInfo
            {
                Provider = ExternalProvider.Google,
                ProviderUserId = json.GetProperty("sub").GetString()!,
                Email = json.GetProperty("email").GetString()!,
                IsEmailVerified = json.TryGetProperty("email_verified", out var verified) && verified.ValueKind is JsonValueKind.True,
                FullName = json.TryGetProperty("name", out var name) ? name.GetString() : null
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

            using var response = await _httpClient.PostAsync("https://oauth2.googleapis.com/token", content, ct);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

            return json.GetProperty("access_token").GetString()!;
        }
    }
}
