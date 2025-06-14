using System.Text.RegularExpressions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Utils;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Infrastructure.Utilities;

namespace YurttaYika.Infrastructure.Clients;

public sealed partial class MailClient : IMailClient
{
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

    private readonly MailSettings _settings;
    private readonly string _baseUrl;


    public MailClient(IOptions<MailSettings> settings, IOptions<AppSettings> appSettings)
    {
        _settings = settings.Value;
        _baseUrl = appSettings.Value.BaseUrl;
    }


    /// <inheritdoc />
    public async Task SendMailVerificationAsync(string toEmail, string toName, string token)
    {
        var (subject, body) = TemplateRenderer.Render("email-verification", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["verificationUrl"] = $"{_baseUrl}/e-posta-dogrula?token={token}"
        });

        await SendAsync(toEmail, subject, body);
    }


    /// <inheritdoc />
    public async Task SendPasswordResetAsync(string toEmail, string toName, string token)
    {
        var (subject, body) = TemplateRenderer.Render("password-reset", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["resetUrl"] = $"{_baseUrl}/sifre-yenile?token={token}"
        });

        await SendAsync(toEmail, subject, body);
    }


    /// <inheritdoc />
    public async Task SendManagerInvitationAsync(string toEmail, string toName, string dormitoryName, string token)
    {
        var (subject, body) = TemplateRenderer.Render("manager-invitation", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["dormitoryName"] = dormitoryName,
            ["invitationUrl"] = $"{_baseUrl}/davet?token={token}"
        });

        await SendAsync(toEmail, subject, body);
    }


    /// <inheritdoc />
    public async Task SendAttendantInvitationAsync(string toEmail, string toName, string dormitoryName, string token)
    {
        var (subject, body) = TemplateRenderer.Render("attendant-invitation", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["dormitoryName"] = dormitoryName,
            ["invitationUrl"] = $"{_baseUrl}/davet?token={token}"
        });

        await SendAsync(toEmail, subject, body);
    }


    /// <inheritdoc />
    public async Task SendApplicationApprovedAsync(string toEmail, string toName, string dormitoryName)
    {
        var (subject, body) = TemplateRenderer.Render("application-approved", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["dormitoryName"] = dormitoryName,
            ["bookingUrl"] = $"{_baseUrl}/randevu-al"
        });

        await SendAsync(toEmail, subject, body);
    }


    /// <inheritdoc />
    public async Task SendApplicationRejectedAsync(string toEmail, string toName, string dormitoryName, string reason)
    {
        var (subject, body) = TemplateRenderer.Render("application-rejected", new Dictionary<string, string>
        {
            ["displayName"] = toName,
            ["dormitoryName"] = dormitoryName,
            ["reason"] = reason,
            ["profileUrl"] = $"{_baseUrl}/basvuru"
        });

        await SendAsync(toEmail, subject, body);
    }


    private async Task SendAsync(string toEmail, string subject, string body)
    {
        using var message = CreateMessage(toEmail, subject, body);
        using var timeout = new CancellationTokenSource(SendTimeout);
        using var client = new SmtpClient();

        await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, timeout.Token);
        await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword, timeout.Token);
        await client.SendAsync(message, timeout.Token);

        try
        {
            await client.DisconnectAsync(true, timeout.Token);
        }
        catch
        {
            // The server has accepted the message; failing here would report a sent e-mail as not sent.
        }
    }


    private MimeMessage CreateMessage(string toEmail, string subject, string body)
    {
        var contentIds = new Dictionary<string, string>();
        var builder = new BodyBuilder();

        // Only the images the body refers to are attached, each one once.
        builder.HtmlBody = ImageAddress().Replace(body, match =>
        {
            var name = match.Groups[1].Value;
            if (!contentIds.TryGetValue(name, out var contentId))
            {
                var content = ReadTemplateImage(name);
                var part = builder.LinkedResources.Add(name, content, new ContentType("image", "png"));
                part.ContentDisposition = new ContentDisposition(ContentDisposition.Inline) { FileName = name };
                contentId = part.ContentId = MimeUtils.GenerateMessageId();
                contentIds.Add(name, contentId);
            }

            return $"src=\"cid:{contentId}\"";
        });

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        message.To.Add(new MailboxAddress(string.Empty, toEmail));
        message.Subject = subject;
        message.Body = builder.ToMessageBody();

        return message;
    }


    private static byte[] ReadTemplateImage(string name)
    {
        using var stream = typeof(MailClient).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The e-mail body refers to the image '{name}', which does not exist.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }


    [GeneratedRegex("src=\"cid:([^\"]+)\"")]
    private static partial Regex ImageAddress();
}
