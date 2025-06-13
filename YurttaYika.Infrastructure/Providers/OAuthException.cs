namespace YurttaYika.Infrastructure.Providers;

/// <summary>
/// An external sign-in failed. The message is for developers; the service shows its own text.
/// </summary>
public sealed class OAuthException(string message, Exception? innerException = null) : Exception(message, innerException);
