namespace YurttaYika.Infrastructure.Settings
{
    public sealed class GoogleOAuthSettings
    {
        public const string SectionName = "OAuthSettings:Google";

        public string ClientId { get; init; } = string.Empty;
        public string ClientSecret { get; init; } = string.Empty;
        public string RedirectUri { get; init; } = string.Empty;
    }
}
