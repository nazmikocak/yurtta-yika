namespace YurttaYika.Service.Exceptions;

/// <summary>
/// The codes sent with every error. Standard codes use the HTTP status code; business rules use four digits.
/// </summary>
public static class ErrorCodes
{
    public const string Prefix = "YIKA";

    public const string BadRequest = "YIKA-400";
    public const string Unauthorized = "YIKA-401";
    public const string NotFound = "YIKA-404";
    public const string TooManyRequests = "YIKA-429";
    public const string Unexpected = "YIKA-500";

    public const string InvalidCredentials = "YIKA-1001";
    public const string EmailNotVerified = "YIKA-1002";
    public const string AccountPassive = "YIKA-1003";
    public const string InvalidLink = "YIKA-1004";
    public const string NationalIdInUse = "YIKA-1005";
    public const string InvalidNationalId = "YIKA-1006";
    public const string WrongCurrentPassword = "YIKA-1007";
    public const string ExternalSignInFailed = "YIKA-1008";
    public const string EmailNotSent = "YIKA-1009";

    public const string DormitoryNotFound = "YIKA-2001";
    public const string AlreadyMember = "YIKA-2002";
}
