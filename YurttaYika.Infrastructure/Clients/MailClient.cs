using System.Globalization;
using System.Text.RegularExpressions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Utils;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Infrastructure.Utilities;

namespace YurttaYika.Infrastructure.Clients
{
    public sealed partial class MailClient : IMailClient
    {
        private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);

        // Gmail accepts at most 100 addresses in one message sent through SMTP.
        private const int AnnouncementGroupSize = 90;

        private const string QrCodeImage = "qr-code.png";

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


        /// <inheritdoc />
        public async Task SendAppointmentBookedAsync(AppointmentResponseDto appointment, byte[] qrCode)
        {
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            // The deadline of an early booking can fall on the day before.
            var cancelFormat = appointment.CancelUntil.Date.Equals(appointment.StartsAt.Date) ? "HH.mm" : "d MMMM HH.mm";
            var (subject, body) = TemplateRenderer.Render("appointment-booked", new Dictionary<string, string>
            {
                ["displayName"] = appointment.FirstName,
                ["dormitoryName"] = appointment.DormitoryName,
                ["laundryRoomName"] = appointment.LaundryRoomName,
                ["operation"] = appointment.MachineType.Equals(MachineType.Washing) ? "yıkama" : "kurutma",
                ["timeRange"] = $"{appointment.StartsAt:HH.mm} - {appointment.EndsAt:HH.mm}",
                ["date"] = appointment.StartsAt.ToString("d MMMM yyyy, dddd", culture),
                ["machineName"] = appointment.MachineName,
                ["studentName"] = $"{appointment.FirstName} {appointment.LastName}",
                ["ticketCode"] = appointment.TicketCode,
                ["cancelUrl"] = $"{_baseUrl}/biletlerim/{appointment.Id}",
                ["checkInStart"] = appointment.CheckInOpensAt.ToString("HH.mm", culture),
                ["checkInEnd"] = appointment.CheckInClosesAt.ToString("HH.mm", culture),
                ["cancelDeadline"] = appointment.CancelUntil.ToString(cancelFormat, culture)
            });

            await SendAsync(appointment.Email, subject, body, qrCode);
        }


        /// <inheritdoc />
        public async Task SendAppointmentCancelledAsync(AppointmentResponseDto appointment)
        {
            var (subject, body) = TemplateRenderer.Render("appointment-cancelled", new Dictionary<string, string>
            {
                ["displayName"] = appointment.FirstName,
                ["appointmentTime"] = appointment.StartsAt.ToString("d MMMM HH.mm", CultureInfo.GetCultureInfo("tr-TR")),
                ["operation"] = appointment.MachineType.Equals(MachineType.Washing) ? "yıkama" : "kurutma",
                ["bookingUrl"] = $"{_baseUrl}/randevu-al"
            });

            await SendAsync(appointment.Email, subject, body);
        }


        /// <inheritdoc />
        public async Task<int> SendAppointmentsCancelledAsync(IReadOnlyList<AppointmentResponseDto> appointments, CancellationReason reason)
        {
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            var reasonText = reason switch
            {
                CancellationReason.MachineFault => "Seçtiğiniz makine kullanıma kapatıldığı",
                CancellationReason.MachineRemoved => "Seçtiğiniz makine kaldırıldığı",
                CancellationReason.RoomClosed => "Çamaşırhane kullanıma kapatıldığı",
                CancellationReason.ScheduleChanged => "Çamaşırhanenin çalışma saatleri değiştiği",
                _ => "Yurt yönetimi iptal ettiği"
            };

            var sentCount = 0;
            using var client = new SmtpClient();
            foreach (var appointment in appointments)
            {
                var (subject, body) = TemplateRenderer.Render("appointment-cancelled-by-dormitory", new Dictionary<string, string>
                {
                    ["displayName"] = appointment.FirstName,
                    ["reason"] = reasonText,
                    ["appointmentTime"] = appointment.StartsAt.ToString("d MMMM HH.mm", culture),
                    ["operation"] = appointment.MachineType.Equals(MachineType.Washing) ? "yıkama" : "kurutma",
                    ["bookingUrl"] = $"{_baseUrl}/randevu-al"
                });

                try
                {
                    using var message = CreateMessage(appointment.Email, subject, body);
                    using var timeout = new CancellationTokenSource(SendTimeout);
                    if (!client.IsConnected)
                    {
                        await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, timeout.Token);
                        await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword, timeout.Token);
                    }

                    await client.SendAsync(message, timeout.Token);
                    sentCount++;
                }
                catch when (!client.IsConnected || !client.IsAuthenticated)
                {
                    // The server cannot be reached; waiting for it again for every other student would take minutes.
                    break;
                }
                catch
                {
                    // One wrong address must not keep the other students from hearing about it.
                }
            }

            return appointments.Count - sentCount;
        }


        /// <inheritdoc />
        public async Task<int> SendAnnouncementAsync(IReadOnlyList<string> toEmails, string title, string content, string senderName)
        {
            var (subject, body) = TemplateRenderer.Render("announcement", new Dictionary<string, string>
            {
                ["title"] = title,
                ["content"] = content,
                ["senderName"] = senderName
            });

            var sentCount = 0;
            using var client = new SmtpClient();
            foreach (var group in toEmails.Chunk(AnnouncementGroupSize))
            {
                try
                {
                    using var message = CreateMessage(_settings.SenderEmail, subject, body);
                    message.Bcc.AddRange(group.Select(email => new MailboxAddress(string.Empty, email)));

                    using var timeout = new CancellationTokenSource(SendTimeout);
                    if (!client.IsConnected)
                    {
                        await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, timeout.Token);
                        await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword, timeout.Token);
                    }

                    await client.SendAsync(message, timeout.Token);
                    sentCount += group.Length;
                }
                catch when (!client.IsConnected || !client.IsAuthenticated)
                {
                    // The server cannot be reached; the remaining groups would wait for it in vain.
                    break;
                }
                catch
                {
                    // A group that is not accepted must not keep the others from getting the announcement.
                }
            }

            return toEmails.Count - sentCount;
        }


        private async Task SendAsync(string toEmail, string subject, string body, byte[]? qrCode = null)
        {
            using var message = CreateMessage(toEmail, subject, body, qrCode);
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


        private MimeMessage CreateMessage(string toEmail, string subject, string body, byte[]? qrCode = null)
        {
            var contentIds = new Dictionary<string, string>();
            var builder = new BodyBuilder();

            // Only the images the body refers to are attached, each one once.
            builder.HtmlBody = ImageAddress().Replace(body, match =>
            {
                var name = match.Groups[1].Value;
                if (!contentIds.TryGetValue(name, out var contentId))
                {
                    var content = name.Equals(QrCodeImage) && qrCode is not null ? qrCode : ReadTemplateImage(name);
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
}
