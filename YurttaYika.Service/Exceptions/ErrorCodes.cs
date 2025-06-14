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
}
