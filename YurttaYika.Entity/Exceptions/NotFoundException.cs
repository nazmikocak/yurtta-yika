namespace YurttaYika.Entity.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message, string code) : base(message)
    {
        Code = code;
    }


    public string Code { get; }
}
