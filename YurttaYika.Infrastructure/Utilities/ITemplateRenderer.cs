namespace YurttaYika.Infrastructure.Utilities;

/// <summary>
/// Fills the e-mail templates.
/// </summary>
public interface ITemplateRenderer
{
    /// <summary>
    /// Fills a template and places it in the common e-mail layout.
    /// </summary>
    /// <remarks>
    /// Values are plain text: they are HTML-encoded and their line breaks are kept. A value is never read as a template
    /// again, even if it contains <c>{{...}}</c>.
    /// </remarks>
    /// <param name="templateName">One of the <see cref="TemplateNames"/> constants.</param>
    /// <param name="values">Every value the template asks for, by name.</param>
    /// <exception cref="InvalidOperationException">The template does not exist or a value is missing.</exception>
    RenderedTemplate Render(string templateName, IReadOnlyDictionary<string, string> values);
}
