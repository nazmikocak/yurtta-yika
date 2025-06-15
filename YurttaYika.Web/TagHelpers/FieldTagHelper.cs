using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Shared part of the form components: label, hint, validation message and the attributes given in the view.
    /// </summary>
    /// <remarks>
    /// With <c>asp-for</c> the name, the value and the validation rules come from the model. Attributes the component does
    /// not know are written to the control, except <c>class</c>, which stays on the frame.
    /// </remarks>
    public abstract class FieldTagHelper : TagHelper
    {
        protected FieldTagHelper(IHtmlGenerator generator)
        {
            Generator = generator;
        }


        [HtmlAttributeName("asp-for")]
        public ModelExpression? For { get; set; }

        /// <summary>
        /// The text of the label; the display name of the model property when it is not given.
        /// </summary>
        public string? Label { get; set; }

        public string? Hint { get; set; }

        /// <summary>
        /// The name of a control that has no <c>asp-for</c>.
        /// </summary>
        public string? Name { get; set; }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        protected IHtmlGenerator Generator { get; }

        protected string FieldName
            => For is null ? Name ?? string.Empty : ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(For.Name);

        protected string FieldId
            => TagBuilder.CreateSanitizedId(FieldName, Generator.IdAttributeDotReplacement);

        protected string? LabelText
            => Label ?? For?.Metadata.DisplayName;


        /// <summary>
        /// Takes the attributes written in the view off the frame, so they can be put on the control.
        /// </summary>
        protected static Dictionary<string, object?> TakeAttributes(TagHelperOutput output)
        {
            var attributes = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var attribute in output.Attributes.Where(attribute => !attribute.Name.Equals("class", StringComparison.OrdinalIgnoreCase)).ToList())
            {
                // An attribute written without a value has a null value here and would be dropped.
                attributes[attribute.Name] = attribute.Value is null
                    ? string.Empty
                    : attribute.Value is IHtmlContent html ? ReadHtml(html) : attribute.Value;
                output.Attributes.Remove(attribute);
            }

            return attributes;
        }


        /// <summary>
        /// Writes the message line and marks the field when the server has rejected its value.
        /// </summary>
        protected void AppendMessage(TagHelperOutput output, TagBuilder control)
        {
            var error = ViewContext.ViewData.ModelState.TryGetValue(FieldName, out var entry)
                && entry.ValidationState.Equals(ModelValidationState.Invalid)
                ? entry.Errors.FirstOrDefault()?.ErrorMessage
                : null;

            var id = control.Attributes.TryGetValue("id", out var controlId) && !string.IsNullOrEmpty(controlId) ? controlId : FieldId;
            var message = Markup.Element("small", "field__message", error ?? Hint);
            message.Attributes["id"] = $"{id}-message";
            message.Attributes["data-hint"] = Hint ?? string.Empty;

            control.Attributes["aria-describedby"] = $"{id}-message";
            if (control.Attributes.ContainsKey("data-val-required"))
            {
                control.Attributes["aria-required"] = "true";
            }

            if (error is not null)
            {
                output.AddClass("field--invalid", HtmlEncoder.Default);
                control.Attributes["aria-invalid"] = "true";
            }

            output.Content.AppendHtml(message);
        }


        private static string ReadHtml(IHtmlContent html)
        {
            using var writer = new StringWriter();
            html.WriteTo(writer, HtmlEncoder.Default);
            // The value is encoded again when the control is written.
            return System.Net.WebUtility.HtmlDecode(writer.ToString());
        }
    }
}
