using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Infrastructure.Settings;

public sealed class AppSettings
{
    public const string SectionName = "AppSettings";

    /// <summary>
    /// The public address of the site without a trailing slash; links in e-mails start with it.
    /// </summary>
    [Required]
    [Url]
    [RegularExpression("^.*[^/]$", ErrorMessage = "AppSettings:BaseUrl must not end with a slash.")]
    public string BaseUrl { get; init; } = string.Empty;
}
