using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Infrastructure.Clients
{
    /// <summary>
    /// Sends the e-mails of the application through the configured SMTP account.
    /// </summary>
    /// <remarks>
    /// Every method throws when the server does not accept the message; nothing is tried again.
    /// </remarks>
    public interface IMailClient
    {
        /// <summary>
        /// Sends the link that verifies the address of a new account.
        /// </summary>
        Task SendMailVerificationAsync(string toEmail, string toName, string token);

        /// <summary>
        /// Sends the link that lets the user choose a new password.
        /// </summary>
        Task SendPasswordResetAsync(string toEmail, string toName, string token);

        /// <summary>
        /// Sends a dormitory manager the link that lets them choose a password.
        /// </summary>
        Task SendManagerInvitationAsync(string toEmail, string toName, string dormitoryName, string token);

        /// <summary>
        /// Sends an attendant the link that lets them choose a password.
        /// </summary>
        Task SendAttendantInvitationAsync(string toEmail, string toName, string dormitoryName, string token);

        /// <summary>
        /// Tells a student that the dormitory has approved the application.
        /// </summary>
        Task SendApplicationApprovedAsync(string toEmail, string toName, string dormitoryName);

        /// <summary>
        /// Tells a student why the dormitory has rejected the application.
        /// </summary>
        Task SendApplicationRejectedAsync(string toEmail, string toName, string dormitoryName, string reason);

        /// <summary>
        /// Sends the ticket of a new booking.
        /// </summary>
        /// <param name="qrCode">The PNG image of the QR code on the ticket.</param>
        Task SendAppointmentBookedAsync(AppointmentResponseDto appointment, byte[] qrCode);

        /// <summary>
        /// Confirms a booking that the student has cancelled.
        /// </summary>
        Task SendAppointmentCancelledAsync(AppointmentResponseDto appointment);

        /// <summary>
        /// Tells every student whose booking the dormitory has cancelled why it did so.
        /// </summary>
        /// <remarks>
        /// All messages share one connection. A message that fails does not stop the others and does not throw.
        /// </remarks>
        /// <returns>The number of messages that could not be sent.</returns>
        Task<int> SendAppointmentsCancelledAsync(IReadOnlyList<AppointmentResponseDto> appointments, CancellationReason reason);

        /// <summary>
        /// Sends an announcement to many people without showing them the addresses of each other.
        /// </summary>
        /// <remarks>
        /// The addresses are split into groups that share one message. A group that fails does not stop the others and
        /// does not throw.
        /// </remarks>
        /// <returns>The number of people the announcement could not be sent to.</returns>
        Task<int> SendAnnouncementAsync(IReadOnlyList<string> toEmails, string title, string content, string senderName);
    }
}
