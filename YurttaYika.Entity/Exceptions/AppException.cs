namespace YurttaYika.Entity.Exceptions;

/// <summary>
/// An expected failure whose message can be shown to the user.
/// </summary>
/// <remarks>Each derived type stands for one HTTP status code; the web layer does the mapping.</remarks>
public abstract class AppException : Exception
{
    protected AppException(string message, string code) : base(message)
    {
        Code = code;
    }


    /// <summary>
    /// The error code from <c>ErrorCodes</c>, for example <c>YIKA-404</c>.
    /// </summary>
    public string Code { get; }
}
