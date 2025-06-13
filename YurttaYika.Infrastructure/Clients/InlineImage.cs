namespace YurttaYika.Infrastructure.Clients;

/// <summary>
/// A PNG image inside an e-mail.
/// </summary>
/// <param name="ContentId">The name the body uses after <c>cid:</c>, for example <c>qr-code.png</c>.</param>
public sealed record InlineImage(string ContentId, byte[] Content);
