namespace YurttaYika.Infrastructure.Settings
{
    public sealed class MicrosoftOAuthSettings
    {
        public const string SectionName = "OAuthSettings:Microsoft";

        public string ClientId { get; init; } = string.Empty;
        public string ClientSecret { get; init; } = string.Empty;
        public string TenantId { get; init; } = string.Empty;
        public string RedirectUri { get; init; } = string.Empty;
    }
}
