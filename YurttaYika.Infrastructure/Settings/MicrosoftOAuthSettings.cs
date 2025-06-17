namespace YurttaYika.Infrastructure.Settings
{
    public sealed class MicrosoftOAuthSettings
    {
        public string ClientId { get; init; } = null!;
        public string ClientSecret { get; init; } = null!;
        public string TenantId { get; init; } = null!;
        public string RedirectUri { get; init; } = null!;
    }
}
