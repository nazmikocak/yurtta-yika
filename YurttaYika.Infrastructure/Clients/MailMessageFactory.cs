using System.Text.RegularExpressions;
using MimeKit;
using MimeKit.Utils;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Infrastructure.Utilities;

namespace YurttaYika.Infrastructure.Clients;

/// <summary>
/// Builds the message that <see cref="MailClient"/> sends.
/// </summary>
public static partial class MailMessageFactory
{
    /// <summary>
    /// Attaches the images the body refers to and gives each one a unique content id.
    /// </summary>
    /// <exception cref="InvalidOperationException">The body refers to an image that was not given.</exception>
    public static MimeMessage Create(
        MailSettings settings,
        string to,
        string subject,
        string body,
        IReadOnlyList<InlineImage>? inlineImages)
    {
        var images = TemplateResources.GetImages().Concat(inlineImages ?? []).ToDictionary(image => image.ContentId);
        var addresses = new Dictionary<string, string>();
        var builder = new BodyBuilder();

        builder.HtmlBody = ImageAddress().Replace(body, match =>
        {
            var name = match.Groups[1].Value;
            if (!images.TryGetValue(name, out var image))
            {
                throw new InvalidOperationException($"The e-mail body refers to the image '{name}', which was not given.");
            }

            if (!addresses.TryGetValue(name, out var contentId))
            {
                var part = builder.LinkedResources.Add(name, image.Content, new ContentType("image", "png"));
                part.ContentDisposition = new ContentDisposition(ContentDisposition.Inline) { FileName = name };
                contentId = part.ContentId = MimeUtils.GenerateMessageId();
                addresses.Add(name, contentId);
            }

            return $"src=\"cid:{contentId}\"";
        });

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
        message.To.Add(new MailboxAddress(string.Empty, to));
        message.Subject = subject;
        message.Body = builder.ToMessageBody();

        return message;
    }


    [GeneratedRegex("src=\"cid:([^\"]+)\"")]
    private static partial Regex ImageAddress();
}
