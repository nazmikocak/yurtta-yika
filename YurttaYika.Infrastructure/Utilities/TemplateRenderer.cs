using System.Net;
using System.Text.RegularExpressions;

namespace YurttaYika.Infrastructure.Utilities;

public sealed partial class TemplateRenderer : ITemplateRenderer
{
    private const string LayoutName = "_layout";
    private const string SubjectPrefix = "Subject:";

    private readonly TimeProvider _timeProvider;


    public TemplateRenderer(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }


    /// <inheritdoc />
    public RenderedTemplate Render(string templateName, IReadOnlyDictionary<string, string> values)
    {
        // The first line of a template is its subject, the rest is its content.
        var template = TemplateResources.GetTemplate(templateName);
        var lineEnd = template.IndexOf('\n');
        if (!template.StartsWith(SubjectPrefix, StringComparison.Ordinal) || lineEnd < 0)
        {
            throw new InvalidOperationException($"The template '{templateName}' has no subject line.");
        }

        var subjectLine = template[SubjectPrefix.Length..lineEnd].Trim();
        var subject = Fill(subjectLine, values, templateName, value => LineBreak().Replace(value, " "));
        var content = Fill(template[(lineEnd + 1)..], values, templateName, Encode);

        // The content is already HTML, so the layout takes its values as they are.
        var layoutValues = new Dictionary<string, string>
        {
            ["subject"] = Encode(subject),
            ["content"] = content,
            ["year"] = _timeProvider.GetUtcNow().Year.ToString()
        };
        var body = Fill(TemplateResources.GetTemplate(LayoutName), layoutValues, LayoutName, value => value);

        return new RenderedTemplate(subject, body);
    }


    private static string Fill(
        string template,
        IReadOnlyDictionary<string, string> values,
        string templateName,
        Func<string, string> convert)
    {
        return Placeholder().Replace(template, match =>
        {
            var name = match.Groups[1].Value;
            return values.TryGetValue(name, out var value) && value is not null
                ? convert(value)
                : throw new InvalidOperationException($"The template '{templateName}' needs a value for '{name}'.");
        });
    }


    private static string Encode(string value)
        => LineBreak().Replace(WebUtility.HtmlEncode(value), "<br>");


    [GeneratedRegex(@"\{\{(\w+)\}\}")]
    private static partial Regex Placeholder();


    [GeneratedRegex(@"\r\n|\r|\n")]
    private static partial Regex LineBreak();
}
