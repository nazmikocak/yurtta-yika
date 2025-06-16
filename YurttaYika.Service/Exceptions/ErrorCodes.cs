namespace YurttaYika.Service.Exceptions
{
    /// <summary>
    /// The codes sent with every error. Standard codes use the HTTP status code; business rules use four digits.
    /// </summary>
    public static class ErrorCodes
    {
        public const string Prefix = "YY";

        public const string BadRequest = "YY-400";
        public const string Unauthorized = "YY-401";
        public const string NotFound = "YY-404";
        public const string TooManyRequests = "YY-429";
        public const string Unexpected = "YY-500";

        public const string InvalidCredentials = "YY-1001";
        public const string EmailNotVerified = "YY-1002";
        public const string AccountPassive = "YY-1003";
        public const string InvalidLink = "YY-1004";
        public const string NationalIdInUse = "YY-1005";
        public const string InvalidNationalId = "YY-1006";
        public const string WrongCurrentPassword = "YY-1007";
        public const string ExternalSignInFailed = "YY-1008";
        public const string EmailNotSent = "YY-1009";

        public const string DormitoryNotFound = "YY-2001";
        public const string AlreadyMember = "YY-2002";
        public const string EmailInUse = "YY-2003";
        public const string DormitoryNameInUse = "YY-2004";
        public const string DormitoryHasMembers = "YY-2005";
        public const string DistrictNotFound = "YY-2006";
        public const string ManagerDetailsMissing = "YY-2007";
        public const string UserNotFound = "YY-2008";
        public const string ProtectedAccount = "YY-2009";
        public const string StudentNotFound = "YY-2010";
        public const string ApplicationNotPending = "YY-2011";
        public const string AttendantNotFound = "YY-2012";
        public const string InvitationAlreadyAccepted = "YY-2013";

        public const string LaundryRoomNotFound = "YY-3001";
        public const string LaundryRoomNameInUse = "YY-3002";
        public const string LaundryRoomInUse = "YY-3003";
        public const string LayoutOutOfBounds = "YY-3004";
        public const string InvalidLayout = "YY-3005";
        public const string LayoutChanged = "YY-3006";
        public const string MachineNotFound = "YY-3007";
        public const string MachineCodeInUse = "YY-3008";
        public const string MachineInUse = "YY-3009";
        public const string AppointmentsAffected = "YY-3010";
        public const string InvalidHours = "YY-3011";
        public const string InvalidCheckInWindow = "YY-3012";
        public const string ClosureDateInUse = "YY-3013";
        public const string ClosureNotFound = "YY-3014";
        public const string ClosureInPast = "YY-3015";
        public const string FaultNotFound = "YY-3016";
        public const string FaultAlreadyOpen = "YY-3017";
        public const string FaultAlreadyResolved = "YY-3018";

        public const string AppointmentNotFound = "YY-4001";
        public const string BookingBlocked = "YY-4002";
        public const string SlotTaken = "YY-4003";
        public const string SlotNotBookable = "YY-4004";
        public const string DailyLimitReached = "YY-4005";
        public const string MachineNotAvailable = "YY-4006";
        public const string CancelDeadlinePassed = "YY-4007";
        public const string AppointmentNotOpen = "YY-4008";
        public const string NotApprovedStudent = "YY-4009";
        public const string TicketNotFound = "YY-4010";
        public const string TicketCancelled = "YY-4011";
        public const string TicketAlreadyUsed = "YY-4012";
        public const string CheckInNotOpen = "YY-4013";
        public const string CheckInClosed = "YY-4014";

        public const string AnnouncementNotFound = "YY-5001";
        public const string InvalidAnnouncementDates = "YY-5002";
        public const string AnnouncementEmailNotPossible = "YY-5003";

        public const string ContactMessageNotFound = "YY-6001";
        public const string ContactDormitoryMissing = "YY-6002";
    }
}
