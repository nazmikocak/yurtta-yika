namespace YurttaYika.Entity.Exceptions;

public sealed class BadGatewayException(string message, string code) : AppException(message, code);
