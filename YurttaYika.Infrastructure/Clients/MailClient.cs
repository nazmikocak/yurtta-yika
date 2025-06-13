using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using YurttaYika.Infrastructure.Settings;

namespace YurttaYika.Infrastructure.Clients;

public sealed class MailClient : IMailClient
{
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    private readonly MailSettings _settings;


    public MailClient(IOptions<MailSettings> settings)
    {
        _settings = settings.Value;
    }


    /// <inheritdoc />
    public async Task SendAsync(
        string to,
        string subject,
        string body,
        IReadOnlyList<InlineImage>? inlineImages = null,
        CancellationToken ct = default)
    {
        using var message = MailMessageFactory.Create(_settings, to, subject, body, inlineImages);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(SendTimeout);

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, timeout.Token);
            await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword, timeout.Token);
            await client.SendAsync(message, timeout.Token);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException("The mail server did not answer in time.", ex);
        }

        try
        {
            await client.DisconnectAsync(true, timeout.Token);
        }
        catch
        {
            // The server has accepted the message; failing here would make the queue send it a second time.
        }
    }
}
