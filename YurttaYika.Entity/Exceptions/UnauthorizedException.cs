namespace YurttaYika.Entity.Exceptions;

public sealed class UnauthorizedException(string message, string code) : AppException(message, code);
