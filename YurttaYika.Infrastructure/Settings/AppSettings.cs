using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Infrastructure.Settings;

public sealed class AppSettings
{
    public const string SectionName = "App";

    /// <summary>
    /// The public address of the site without a trailing slash; links in e-mails start with it.
    /// </summary>
    [Required]
    [Url]
    [RegularExpression("^.*[^/]$", ErrorMessage = "App:BaseUrl must not end with a slash.")]
    public string BaseUrl { get; init; } = string.Empty;
}
