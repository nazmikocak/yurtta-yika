namespace YurttaYika.Entity.Exceptions;

public sealed class ConflictException(string message, string code) : AppException(message, code);
