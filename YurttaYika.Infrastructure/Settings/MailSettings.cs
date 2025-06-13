using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Infrastructure.Settings;

public sealed class MailSettings
{
    public const string SectionName = "MailSettings";

    [Required]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; init; }

    [Required]
    [EmailAddress]
    public string SenderEmail { get; init; } = string.Empty;

    [Required]
    public string SenderName { get; init; } = string.Empty;

    /// <summary>
    /// The application password of the Gmail account, not the account password.
    /// </summary>
    [Required]
    public string AppPassword { get; init; } = string.Empty;
}
