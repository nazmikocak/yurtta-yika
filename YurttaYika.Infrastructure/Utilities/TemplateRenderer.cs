using System.Net;
using System.Text.RegularExpressions;

namespace YurttaYika.Infrastructure.Utilities
{
    /// <summary>
    /// Fills the e-mail templates and places them in the common layout.
    /// </summary>
    public static partial class TemplateRenderer
    {
        private const string SubjectPrefix = "Subject:";


        /// <summary>
        /// Returns the subject and the complete HTML document; the values are plain text and are encoded here.
        /// </summary>
        /// <exception cref="InvalidOperationException">The template does not exist or a value is missing.</exception>
        public static (string Subject, string Body) Render(string templateName, Dictionary<string, string> variables)
        {
            // The first line of a template is its subject, the rest is its content.
            var template = ReadTemplate(templateName);
            var lineEnd = template.IndexOf('\n');
            var subject = Fill(template[SubjectPrefix.Length..lineEnd].Trim(), variables, value => LineBreak().Replace(value, " "));
            var content = Fill(template[(lineEnd + 1)..], variables, Encode);

            // The content is already HTML, so the layout takes its values as they are.
            var body = Fill(ReadTemplate("_layout"), new Dictionary<string, string>
            {
                ["subject"] = Encode(subject),
                ["content"] = content,
                ["year"] = DateTimeOffset.UtcNow.Year.ToString()
            }, value => value);

            return (subject, body);
        }


        private static string ReadTemplate(string templateName)
        {
            using var stream = typeof(TemplateRenderer).Assembly.GetManifestResourceStream($"{templateName}.html")
                ?? throw new InvalidOperationException($"Template not found: {templateName}");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }


        private static string Fill(string template, Dictionary<string, string> variables, Func<string, string> convert)
        {
            return Placeholder().Replace(template, match => variables.TryGetValue(match.Groups[1].Value, out var value)
                ? convert(value)
                : throw new InvalidOperationException($"The template needs a value for '{match.Groups[1].Value}'."));
        }


        private static string Encode(string value)
            => LineBreak().Replace(WebUtility.HtmlEncode(value), "<br>");


        [GeneratedRegex(@"\{\{(\w+)\}\}")]
        private static partial Regex Placeholder();


        [GeneratedRegex(@"\r\n|\r|\n")]
        private static partial Regex LineBreak();
    }
}
