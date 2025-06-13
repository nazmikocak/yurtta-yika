namespace YurttaYika.Infrastructure.Utilities;

/// <summary>
/// An e-mail that is ready to be queued.
/// </summary>
/// <param name="Subject">Plain text on a single line.</param>
/// <param name="Body">The complete HTML document.</param>
public sealed record RenderedTemplate(string Subject, string Body);
