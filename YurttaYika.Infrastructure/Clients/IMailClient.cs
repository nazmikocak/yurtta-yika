namespace YurttaYika.Infrastructure.Clients;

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
}
