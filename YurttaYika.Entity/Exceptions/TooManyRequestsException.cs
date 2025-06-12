namespace YurttaYika.Entity.Exceptions;

public sealed class TooManyRequestsException(string message, string code) : AppException(message, code);
