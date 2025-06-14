namespace YurttaYika.Service.Exceptions;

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
}
