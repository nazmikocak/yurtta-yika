namespace YurttaYika.Infrastructure.Clients;

/// <summary>
/// Sends e-mails through the configured SMTP account.
/// </summary>
public interface IMailClient
{
    /// <summary>
    /// Sends one HTML e-mail.
    /// </summary>
    /// <remarks>
    /// The pictures of the templates are attached automatically when the body refers to them. Throws when the server
    /// does not accept the message within 30 seconds; the caller decides whether to try again.
    /// </remarks>
    /// <param name="inlineImages">Other images the body refers to with <c>cid:</c> addresses.</param>
    /// <exception cref="InvalidOperationException">The body refers to an image that was not given.</exception>
    /// <exception cref="TimeoutException">The server did not answer in time.</exception>
    Task SendAsync(
        string to,
        string subject,
        string body,
        IReadOnlyList<InlineImage>? inlineImages = null,
        CancellationToken ct = default);
}
