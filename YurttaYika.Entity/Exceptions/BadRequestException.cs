namespace YurttaYika.Entity.Exceptions;

public sealed class BadRequestException(string message, string code) : AppException(message, code);
