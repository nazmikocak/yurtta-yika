namespace YurttaYika.Infrastructure.Utilities;

/// <summary>
/// The e-mail templates; each constant is the name of a file in the <c>Templates</c> folder.
/// </summary>
public static class TemplateNames
{
    public const string EmailVerification = "email-verification";
    public const string PasswordReset = "password-reset";
    public const string ApplicationApproved = "application-approved";
    public const string ApplicationRejected = "application-rejected";
    public const string ManagerInvitation = "manager-invitation";
    public const string AttendantInvitation = "attendant-invitation";
    public const string AppointmentBooked = "appointment-booked";
    public const string AppointmentCancelled = "appointment-cancelled";
    public const string AppointmentCancelledByDormitory = "appointment-cancelled-by-dormitory";
    public const string Announcement = "announcement";

    /// <summary>
    /// The content id of the QR code that the caller gives with <see cref="AppointmentBooked"/>.
    /// </summary>
    public const string QrCodeImage = "qr-code.png";
}
