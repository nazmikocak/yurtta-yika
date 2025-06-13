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
    public const string Unexpected = "YIKA-500";

    public const string InvalidCredentials = "YIKA-1001";
}
