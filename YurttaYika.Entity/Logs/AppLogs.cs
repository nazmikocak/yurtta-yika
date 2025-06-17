using Microsoft.Extensions.Logging;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Logs
{
    public static partial class AppLogs
    {
        [LoggerMessage(EventName = "AnnouncementsRead", Level = LogLevel.Debug,
            Message = "{AnnouncementCount} announcements were read by user {UserId}.")]
        public static partial void AnnouncementsRead(this ILogger logger, int announcementCount, Guid userId);


        [LoggerMessage(EventName = "AnnouncementRead", Level = LogLevel.Debug,
            Message = "Announcement {AnnouncementId} was read by user {UserId}.")]
        public static partial void AnnouncementRead(this ILogger logger, Guid announcementId, Guid userId);


        [LoggerMessage(EventName = "AnnouncementCreated", Level = LogLevel.Information,
            Message = "Announcement {AnnouncementId} was created by user {UserId}.")]
        public static partial void AnnouncementCreated(this ILogger logger, Guid announcementId, Guid userId);


        [LoggerMessage(EventName = "AnnouncementUpdated", Level = LogLevel.Information,
            Message = "Announcement {AnnouncementId} was updated by user {UserId}.")]
        public static partial void AnnouncementUpdated(this ILogger logger, Guid announcementId, Guid userId);


        [LoggerMessage(EventName = "AnnouncementDeleted", Level = LogLevel.Information,
            Message = "Announcement {AnnouncementId} was deleted by user {UserId}.")]
        public static partial void AnnouncementDeleted(this ILogger logger, Guid announcementId, Guid userId);


        [LoggerMessage(EventName = "NotificationsRead", Level = LogLevel.Debug,
            Message = "{NotificationCount} notifications were read by user {UserId}.")]
        public static partial void NotificationsRead(this ILogger logger, int notificationCount, Guid userId);


        [LoggerMessage(EventName = "NotificationsMarkedRead", Level = LogLevel.Information,
            Message = "Notifications of user {UserId} were marked as read.")]
        public static partial void NotificationsMarkedRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "BookingRead", Level = LogLevel.Debug,
            Message = "Booking page was read by user {UserId}.")]
        public static partial void BookingRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "AvailabilityRead", Level = LogLevel.Debug,
            Message = "Availability of laundry room {LaundryRoomId} was read by user {UserId}.")]
        public static partial void AvailabilityRead(this ILogger logger, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "AppointmentsCreated", Level = LogLevel.Information,
            Message = "Appointments {AppointmentIds} were created by user {UserId}.")]
        public static partial void AppointmentsCreated(this ILogger logger, IEnumerable<Guid> appointmentIds, Guid userId);


        [LoggerMessage(EventName = "AppointmentsRead", Level = LogLevel.Debug,
            Message = "{AppointmentCount} appointments were read by user {UserId}.")]
        public static partial void AppointmentsRead(this ILogger logger, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "DormitoryAppointmentsRead", Level = LogLevel.Debug,
            Message = "{AppointmentCount} appointments of dormitory {DormitoryId} were read by user {UserId}.")]
        public static partial void DormitoryAppointmentsRead(this ILogger logger, int appointmentCount, Guid dormitoryId, Guid userId);


        [LoggerMessage(EventName = "AppointmentRead", Level = LogLevel.Debug,
            Message = "Appointment {AppointmentId} was read by user {UserId}.")]
        public static partial void AppointmentRead(this ILogger logger, Guid appointmentId, Guid userId);


        [LoggerMessage(EventName = "TicketRead", Level = LogLevel.Debug,
            Message = "Ticket of appointment {AppointmentId} was read by user {UserId}.")]
        public static partial void TicketRead(this ILogger logger, Guid appointmentId, Guid userId);


        [LoggerMessage(EventName = "BookingCompletedRead", Level = LogLevel.Debug,
            Message = "Completed booking of appointment {AppointmentId} was read by user {UserId}.")]
        public static partial void BookingCompletedRead(this ILogger logger, Guid appointmentId, Guid userId);


        [LoggerMessage(EventName = "TicketChecked", Level = LogLevel.Debug,
            Message = "Ticket of appointment {AppointmentId} was checked by user {UserId}.")]
        public static partial void TicketChecked(this ILogger logger, Guid appointmentId, Guid userId);


        [LoggerMessage(EventName = "AppointmentCheckedIn", Level = LogLevel.Information,
            Message = "Appointment {AppointmentId} of user {OwnerUserId} was checked in by user {UserId}.")]
        public static partial void AppointmentCheckedIn(this ILogger logger, Guid appointmentId, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AppointmentCancelled", Level = LogLevel.Information,
            Message = "Appointment {AppointmentId} was cancelled by user {UserId}.")]
        public static partial void AppointmentCancelled(this ILogger logger, Guid appointmentId, Guid userId);


        [LoggerMessage(EventName = "AppointmentCancelledByDormitory", Level = LogLevel.Information,
            Message = "Appointment {AppointmentId} of user {OwnerUserId} was cancelled by user {UserId}.")]
        public static partial void AppointmentCancelledByDormitory(this ILogger logger, Guid appointmentId, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AppointmentBookingEmailFailed", Level = LogLevel.Warning,
            Message = "Booking e-mail of appointment {AppointmentId} could not be sent: {ErrorType} {StatusCode}.")]
        public static partial void AppointmentBookingEmailFailed(this ILogger logger, Guid appointmentId, string errorType, int? statusCode);


        [LoggerMessage(EventName = "CancellationEmailFailed", Level = LogLevel.Warning,
            Message = "Cancellation e-mail of appointment {AppointmentId} could not be sent: {ErrorType} {StatusCode}.")]
        public static partial void CancellationEmailFailed(this ILogger logger, Guid appointmentId, string errorType, int? statusCode);


        [LoggerMessage(EventName = "CancellationEmailsAborted", Level = LogLevel.Warning,
            Message = "Cancellation e-mails could not be sent after {SentCount} of {AppointmentCount} because the mail server is unreachable: {ErrorType} {StatusCode}.")]
        public static partial void CancellationEmailsAborted(this ILogger logger, int sentCount, int appointmentCount, string errorType, int? statusCode);


        [LoggerMessage(EventName = "MailDisconnectFailed", Level = LogLevel.Warning,
            Message = "Mail server connection could not be closed after the message was sent: {ErrorType} {StatusCode}.")]
        public static partial void MailDisconnectFailed(this ILogger logger, string errorType, int? statusCode);


        [LoggerMessage(EventName = "SignInPageRead", Level = LogLevel.Debug,
            Message = "Sign-in page was read.")]
        public static partial void SignInPageRead(this ILogger logger);


        [LoggerMessage(EventName = "SessionRead", Level = LogLevel.Debug,
            Message = "Session of user {UserId} was read.")]
        public static partial void SessionRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "LoginSucceeded", Level = LogLevel.Information,
            Message = "User {UserId} was signed in.")]
        public static partial void LoginSucceeded(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "LoginFailed", Level = LogLevel.Information,
            Message = "User {UserId} could not be signed in because the password is wrong.")]
        public static partial void LoginFailed(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "ExternalLoginSucceeded", Level = LogLevel.Information,
            Message = "User {UserId} was signed in with {Provider}.")]
        public static partial void ExternalLoginSucceeded(this ILogger logger, Guid userId, ExternalProvider provider);


        [LoggerMessage(EventName = "AuthorizationUrlRead", Level = LogLevel.Debug,
            Message = "Authorization URL of {Provider} was read.")]
        public static partial void AuthorizationUrlRead(this ILogger logger, ExternalProvider provider);


        [LoggerMessage(EventName = "UserRegistered", Level = LogLevel.Information,
            Message = "User {UserId} was registered.")]
        public static partial void UserRegistered(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "RegistrationSkipped", Level = LogLevel.Information,
            Message = "User could not be registered because a concurrent request used the same address.")]
        public static partial void RegistrationSkipped(this ILogger logger);


        [LoggerMessage(EventName = "VerificationLinkCreated", Level = LogLevel.Information,
            Message = "Verification link of user {UserId} was created.")]
        public static partial void VerificationLinkCreated(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "EmailVerified", Level = LogLevel.Information,
            Message = "E-mail address of user {UserId} was verified.")]
        public static partial void EmailVerified(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "PasswordResetLinkCreated", Level = LogLevel.Information,
            Message = "Password reset link of user {UserId} was created.")]
        public static partial void PasswordResetLinkCreated(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "PasswordReset", Level = LogLevel.Information,
            Message = "Password of user {UserId} was reset.")]
        public static partial void PasswordReset(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "PasswordChanged", Level = LogLevel.Information,
            Message = "Password of user {UserId} was changed.")]
        public static partial void PasswordChanged(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "InvitationAccepted", Level = LogLevel.Information,
            Message = "Invitation of user {UserId} was accepted.")]
        public static partial void InvitationAccepted(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "CitiesRead", Level = LogLevel.Debug,
            Message = "{CityCount} cities were read.")]
        public static partial void CitiesRead(this ILogger logger, int cityCount);


        [LoggerMessage(EventName = "ContactMessagesRead", Level = LogLevel.Debug,
            Message = "{ContactMessageCount} contact messages were read.")]
        public static partial void ContactMessagesRead(this ILogger logger, int contactMessageCount);


        [LoggerMessage(EventName = "ContactMessageRead", Level = LogLevel.Debug,
            Message = "Contact message {ContactMessageId} was read.")]
        public static partial void ContactMessageRead(this ILogger logger, Guid contactMessageId);


        [LoggerMessage(EventName = "ContactMessageCreated", Level = LogLevel.Information,
            Message = "Contact message {ContactMessageId} with topic {Topic} was created.")]
        public static partial void ContactMessageCreated(this ILogger logger, Guid contactMessageId, ContactTopic topic);


        [LoggerMessage(EventName = "ContactMessageUpdated", Level = LogLevel.Information,
            Message = "Contact message {ContactMessageId} was updated.")]
        public static partial void ContactMessageUpdated(this ILogger logger, Guid contactMessageId);


        [LoggerMessage(EventName = "ContactMessageDeleted", Level = LogLevel.Information,
            Message = "Contact message {ContactMessageId} was deleted.")]
        public static partial void ContactMessageDeleted(this ILogger logger, Guid contactMessageId);


        [LoggerMessage(EventName = "SuperAdminDashboardRead", Level = LogLevel.Debug,
            Message = "Super admin dashboard was read.")]
        public static partial void SuperAdminDashboardRead(this ILogger logger);


        [LoggerMessage(EventName = "ManagerDashboardRead", Level = LogLevel.Debug,
            Message = "Manager dashboard was read by user {UserId}.")]
        public static partial void ManagerDashboardRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "AttendantDashboardRead", Level = LogLevel.Debug,
            Message = "Attendant dashboard was read by user {UserId}.")]
        public static partial void AttendantDashboardRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "StudentDashboardRead", Level = LogLevel.Debug,
            Message = "Student dashboard was read by user {UserId}.")]
        public static partial void StudentDashboardRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "DistrictsRead", Level = LogLevel.Debug,
            Message = "{DistrictCount} districts of city {CityId} were read.")]
        public static partial void DistrictsRead(this ILogger logger, int districtCount, Guid? cityId);


        [LoggerMessage(EventName = "DormitoryStatsRead", Level = LogLevel.Debug,
            Message = "Dormitory stats were read.")]
        public static partial void DormitoryStatsRead(this ILogger logger);


        [LoggerMessage(EventName = "DormitoriesRead", Level = LogLevel.Debug,
            Message = "{DormitoryCount} dormitories were read.")]
        public static partial void DormitoriesRead(this ILogger logger, int dormitoryCount);


        [LoggerMessage(EventName = "DormitoryRead", Level = LogLevel.Debug,
            Message = "Dormitory {DormitoryId} was read.")]
        public static partial void DormitoryRead(this ILogger logger, Guid dormitoryId);


        [LoggerMessage(EventName = "DormitoryCreated", Level = LogLevel.Information,
            Message = "Dormitory {DormitoryId} was created.")]
        public static partial void DormitoryCreated(this ILogger logger, Guid dormitoryId);


        [LoggerMessage(EventName = "DormitoryUpdated", Level = LogLevel.Information,
            Message = "Dormitory {DormitoryId} was updated.")]
        public static partial void DormitoryUpdated(this ILogger logger, Guid dormitoryId);


        [LoggerMessage(EventName = "DormitoryDeleted", Level = LogLevel.Information,
            Message = "Dormitory {DormitoryId} was deleted.")]
        public static partial void DormitoryDeleted(this ILogger logger, Guid dormitoryId);


        [LoggerMessage(EventName = "ManagerInvited", Level = LogLevel.Information,
            Message = "Manager {OwnerUserId} of dormitory {DormitoryId} was invited.")]
        public static partial void ManagerInvited(this ILogger logger, Guid ownerUserId, Guid dormitoryId);


        [LoggerMessage(EventName = "ManagerInvitationRenewed", Level = LogLevel.Information,
            Message = "Invitation of user {OwnerUserId} to dormitory {DormitoryId} was renewed.")]
        public static partial void ManagerInvitationRenewed(this ILogger logger, Guid ownerUserId, Guid dormitoryId);


        [LoggerMessage(EventName = "DormitoryLookupsRead", Level = LogLevel.Debug,
            Message = "{DormitoryCount} dormitory lookups of district {DistrictId} were read.")]
        public static partial void DormitoryLookupsRead(this ILogger logger, int dormitoryCount, Guid districtId);


        [LoggerMessage(EventName = "MembershipFormRead", Level = LogLevel.Debug,
            Message = "Membership form was read by user {UserId}.")]
        public static partial void MembershipFormRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "MembershipCreated", Level = LogLevel.Information,
            Message = "Membership of user {UserId} in dormitory {DormitoryId} was created.")]
        public static partial void MembershipCreated(this ILogger logger, Guid userId, Guid dormitoryId);


        [LoggerMessage(EventName = "RoomChangeRequested", Level = LogLevel.Information,
            Message = "Room change of membership {MembershipId} was requested by user {UserId}.")]
        public static partial void RoomChangeRequested(this ILogger logger, Guid membershipId, Guid userId);


        [LoggerMessage(EventName = "StudentStatsRead", Level = LogLevel.Debug,
            Message = "Student stats of dormitory {DormitoryId} were read by user {UserId}.")]
        public static partial void StudentStatsRead(this ILogger logger, Guid dormitoryId, Guid userId);


        [LoggerMessage(EventName = "StudentsRead", Level = LogLevel.Debug,
            Message = "{StudentCount} students were read by user {UserId}.")]
        public static partial void StudentsRead(this ILogger logger, int studentCount, Guid userId);


        [LoggerMessage(EventName = "StudentRead", Level = LogLevel.Debug,
            Message = "Student {OwnerUserId} was read by user {UserId}.")]
        public static partial void StudentRead(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "MembershipApproved", Level = LogLevel.Information,
            Message = "Membership {MembershipId} of user {OwnerUserId} was approved by user {UserId}.")]
        public static partial void MembershipApproved(this ILogger logger, Guid membershipId, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "MembershipRejected", Level = LogLevel.Information,
            Message = "Membership {MembershipId} of user {OwnerUserId} was rejected by user {UserId}.")]
        public static partial void MembershipRejected(this ILogger logger, Guid membershipId, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "MembershipRoomUpdated", Level = LogLevel.Information,
            Message = "Room of membership {MembershipId} of user {OwnerUserId} was updated by user {UserId}.")]
        public static partial void MembershipRoomUpdated(this ILogger logger, Guid membershipId, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "StudentDeleted", Level = LogLevel.Information,
            Message = "Student {OwnerUserId} was deleted by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void StudentDeleted(this ILogger logger, Guid ownerUserId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "AttendantsRead", Level = LogLevel.Debug,
            Message = "{AttendantCount} attendants were read by user {UserId}.")]
        public static partial void AttendantsRead(this ILogger logger, int attendantCount, Guid userId);


        [LoggerMessage(EventName = "AttendantInvited", Level = LogLevel.Information,
            Message = "Attendant {OwnerUserId} was invited by user {UserId}.")]
        public static partial void AttendantInvited(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AttendantInvitationRenewed", Level = LogLevel.Information,
            Message = "Invitation of attendant {OwnerUserId} was renewed by user {UserId}.")]
        public static partial void AttendantInvitationRenewed(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AttendantUpdated", Level = LogLevel.Information,
            Message = "Attendant {OwnerUserId} was updated by user {UserId}.")]
        public static partial void AttendantUpdated(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AttendantDeleted", Level = LogLevel.Information,
            Message = "Attendant {OwnerUserId} was deleted by user {UserId}.")]
        public static partial void AttendantDeleted(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AttendantCardRead", Level = LogLevel.Debug,
            Message = "Card of attendant {OwnerUserId} was read by user {UserId}.")]
        public static partial void AttendantCardRead(this ILogger logger, Guid ownerUserId, Guid userId);


        [LoggerMessage(EventName = "AttendantCardVerified", Level = LogLevel.Debug,
            Message = "Card of attendant {OwnerUserId} was verified.")]
        public static partial void AttendantCardVerified(this ILogger logger, Guid ownerUserId);


        [LoggerMessage(EventName = "AttendantCardUnrecognized", Level = LogLevel.Debug,
            Message = "An attendant card could not be verified.")]
        public static partial void AttendantCardUnrecognized(this ILogger logger);


        [LoggerMessage(EventName = "LaundryRoomsRead", Level = LogLevel.Debug,
            Message = "{LaundryRoomCount} laundry rooms were read by user {UserId}.")]
        public static partial void LaundryRoomsRead(this ILogger logger, int laundryRoomCount, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomCreated", Level = LogLevel.Information,
            Message = "Laundry room {LaundryRoomId} was created by user {UserId}.")]
        public static partial void LaundryRoomCreated(this ILogger logger, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomUpdated", Level = LogLevel.Information,
            Message = "Laundry room {LaundryRoomId} was updated by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void LaundryRoomUpdated(this ILogger logger, Guid laundryRoomId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomDeleted", Level = LogLevel.Information,
            Message = "Laundry room {LaundryRoomId} was deleted by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void LaundryRoomDeleted(this ILogger logger, Guid laundryRoomId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomRulesRead", Level = LogLevel.Debug,
            Message = "Rules of laundry room {LaundryRoomId} were read by user {UserId}.")]
        public static partial void LaundryRoomRulesRead(this ILogger logger, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomRulesUpdated", Level = LogLevel.Information,
            Message = "Rules of laundry room {LaundryRoomId} were updated by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void LaundryRoomRulesUpdated(this ILogger logger, Guid laundryRoomId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomClosuresRead", Level = LogLevel.Debug,
            Message = "{ClosureCount} closures of laundry room {LaundryRoomId} were read by user {UserId}.")]
        public static partial void LaundryRoomClosuresRead(this ILogger logger, int closureCount, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomClosureCreated", Level = LogLevel.Information,
            Message = "Closure {ClosureId} of laundry room {LaundryRoomId} was created by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void LaundryRoomClosureCreated(this ILogger logger, Guid closureId, Guid laundryRoomId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "LaundryRoomClosureDeleted", Level = LogLevel.Information,
            Message = "Closure {ClosureId} of laundry room {LaundryRoomId} was deleted by user {UserId}.")]
        public static partial void LaundryRoomClosureDeleted(this ILogger logger, Guid closureId, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "LayoutRead", Level = LogLevel.Debug,
            Message = "Layout of laundry room {LaundryRoomId} was read by user {UserId}.")]
        public static partial void LayoutRead(this ILogger logger, Guid laundryRoomId, Guid userId);


        [LoggerMessage(EventName = "LayoutUpdated", Level = LogLevel.Information,
            Message = "Layout of laundry room {LaundryRoomId} was updated by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void LayoutUpdated(this ILogger logger, Guid laundryRoomId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "MachinesRead", Level = LogLevel.Debug,
            Message = "{MachineCount} machines were read by user {UserId}.")]
        public static partial void MachinesRead(this ILogger logger, int machineCount, Guid userId);


        [LoggerMessage(EventName = "MachineUpdated", Level = LogLevel.Information,
            Message = "Machine {MachineId} was updated by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void MachineUpdated(this ILogger logger, Guid machineId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "MachineFaultsRead", Level = LogLevel.Debug,
            Message = "{MachineFaultCount} machine faults were read by user {UserId}.")]
        public static partial void MachineFaultsRead(this ILogger logger, int machineFaultCount, Guid userId);


        [LoggerMessage(EventName = "MachineFaultRead", Level = LogLevel.Debug,
            Message = "Machine fault {MachineFaultId} was read by user {UserId}.")]
        public static partial void MachineFaultRead(this ILogger logger, Guid machineFaultId, Guid userId);


        [LoggerMessage(EventName = "MachineFaultCreated", Level = LogLevel.Information,
            Message = "Machine fault {MachineFaultId} of machine {MachineId} was created by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void MachineFaultCreated(this ILogger logger, Guid machineFaultId, Guid machineId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "MachineFaultUpdated", Level = LogLevel.Information,
            Message = "Machine fault {MachineFaultId} was updated to {Status} by user {UserId}.")]
        public static partial void MachineFaultUpdated(this ILogger logger, Guid machineFaultId, MachineFaultStatus status, Guid userId);


        [LoggerMessage(EventName = "RequestRejected", Level = LogLevel.Information,
            Message = "Request rejected with {ErrorCode}.")]
        public static partial void RequestRejected(this ILogger logger, string errorCode);


        [LoggerMessage(EventName = "RequestValidationFailed", Level = LogLevel.Information,
            Message = "Request rejected with {ErrorCode} for fields {FieldNames}.")]
        public static partial void RequestValidationFailed(this ILogger logger, string errorCode, IEnumerable<string> fieldNames);


        [LoggerMessage(EventName = "RequestThrottled", Level = LogLevel.Warning,
            Message = "Request rejected with {ErrorCode}.")]
        public static partial void RequestThrottled(this ILogger logger, string errorCode);


        [LoggerMessage(EventName = "RequestFailed", Level = LogLevel.Warning,
            Message = "Request failed with {ErrorCode}.")]
        public static partial void RequestFailed(this ILogger logger, Exception? exception, string errorCode);


        [LoggerMessage(EventName = "MailRequestFailed", Level = LogLevel.Warning,
            Message = "Request failed with {ErrorCode}: {ErrorType} {StatusCode}.")]
        public static partial void MailRequestFailed(this ILogger logger, string errorCode, string? errorType, int? statusCode);


        [LoggerMessage(EventName = "RequestCrashed", Level = LogLevel.Error,
            Message = "Request failed with {ErrorCode}.")]
        public static partial void RequestCrashed(this ILogger logger, Exception exception, string errorCode);


        [LoggerMessage(EventName = "UsersRead", Level = LogLevel.Debug,
            Message = "{UserCount} users were read.")]
        public static partial void UsersRead(this ILogger logger, int userCount);


        [LoggerMessage(EventName = "UserActivityUpdated", Level = LogLevel.Information,
            Message = "Active state of user {OwnerUserId} was set to {IsActive} by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void UserActivityUpdated(this ILogger logger, Guid ownerUserId, bool isActive, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "UserDeleted", Level = LogLevel.Information,
            Message = "User {OwnerUserId} was deleted by user {UserId} and {AppointmentCount} appointments were cancelled.")]
        public static partial void UserDeleted(this ILogger logger, Guid ownerUserId, int appointmentCount, Guid userId);


        [LoggerMessage(EventName = "UserAccountRead", Level = LogLevel.Debug,
            Message = "Account of user {UserId} was read.")]
        public static partial void UserAccountRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "PasswordPageRead", Level = LogLevel.Debug,
            Message = "Password page of user {UserId} was read.")]
        public static partial void PasswordPageRead(this ILogger logger, Guid userId);


        [LoggerMessage(EventName = "UserAccountUpdated", Level = LogLevel.Information,
            Message = "Account of user {UserId} was updated.")]
        public static partial void UserAccountUpdated(this ILogger logger, Guid userId);
    }
}
