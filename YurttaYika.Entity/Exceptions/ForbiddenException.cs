namespace YurttaYika.Entity.Exceptions;

public sealed class ForbiddenException(string message, string code) : AppException(message, code);
