using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Infrastructure.Settings;

public sealed class MicrosoftOAuthSettings
{
    public const string SectionName = "OAuthSettings:Microsoft";

    [Required]
    public string ClientId { get; init; } = string.Empty;

    [Required]
    public string ClientSecret { get; init; } = string.Empty;

    /// <summary>
    /// <c>common</c> accepts personal, work and school accounts.
    /// </summary>
    [Required]
    public string TenantId { get; init; } = string.Empty;

    [Required]
    [Url]
    public string RedirectUri { get; init; } = string.Empty;
}
