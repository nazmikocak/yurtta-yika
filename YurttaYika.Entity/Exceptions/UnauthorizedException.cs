namespace YurttaYika.Entity.Exceptions;

public sealed class UnauthorizedException : Exception
{
    public UnauthorizedException(string message, string code) : base(message)
    {
        Code = code;
    }


    public string Code { get; }
}
