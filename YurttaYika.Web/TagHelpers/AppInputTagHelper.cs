using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A labelled text field; with <c>rows</c> it becomes a text area.
    /// </summary>
    [HtmlTargetElement("app-input", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class AppInputTagHelper : FieldTagHelper
    {
        public AppInputTagHelper(IHtmlGenerator generator) : base(generator)
        {
        }


        /// <summary>
        /// The input type; found from the model property when it is not given.
        /// </summary>
        public string? Type { get; set; }

        public string? Value { get; set; }
        public int Rows { get; set; }

        /// <summary>
        /// Lists the password rules under the field and marks the ones that are met.
        /// </summary>
        public bool PasswordRules { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var attributes = TakeAttributes(output);
            attributes["class"] = "field__control";

            var control = CreateControl(attributes);
            var label = Markup.Element("label", "field__label", LabelText);
            label.Attributes["for"] = control.Attributes["id"];

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-field", string.Empty);
            output.Content.AppendHtml(label);
            output.Content.AppendHtml(control);
            AppendMessage(output, control);

            if (PasswordRules)
            {
                var list = Markup.Element("ul", "password-rules");
                list.Attributes["data-password-rules"] = string.Empty;
                foreach (var (rule, text) in new[] { ("length", "En az 8 karakter"), ("upper", "Büyük harf"), ("lower", "Küçük harf"), ("digit", "Rakam") })
                {
                    var item = Markup.Element("li", text: text);
                    item.Attributes["data-rule"] = rule;
                    list.InnerHtml.AppendHtml(item);
                }

                output.Content.AppendHtml(list);
            }
        }


        private TagBuilder CreateControl(Dictionary<string, object?> attributes)
        {
            if (For is null)
            {
                var element = new TagBuilder(Rows > 0 ? "textarea" : "input");
                element.MergeAttributes(attributes);
                element.MergeAttribute("name", FieldName);
                element.MergeAttribute("id", FieldId);
                if (Rows > 0)
                {
                    element.MergeAttribute("rows", Rows.ToString());
                    element.InnerHtml.Append(Value ?? string.Empty);
                    return element;
                }

                element.TagRenderMode = TagRenderMode.SelfClosing;
                element.MergeAttribute("type", Type ?? "text");
                element.MergeAttribute("value", Value);
                return element;
            }

            if (Rows > 0)
            {
                return Generator.GenerateTextArea(ViewContext, For.ModelExplorer, For.Name, Rows, 0, attributes);
            }

            var type = Type ?? FindType(For);
            if (type.Equals("password"))
            {
                // The old password is never written back to the page.
                return Generator.GeneratePassword(ViewContext, For.ModelExplorer, For.Name, value: null, attributes);
            }

            attributes["type"] = type;
            var format = type switch
            {
                "date" => "{0:yyyy-MM-dd}",
                "time" => "{0:HH\\:mm}",
                _ => null
            };
            return Generator.GenerateTextBox(ViewContext, For.ModelExplorer, For.Name, Value ?? For.Model, format, attributes);
        }


        private static string FindType(ModelExpression expression)
        {
            return expression.Metadata.DataTypeName switch
            {
                nameof(DataType.Password) => "password",
                nameof(DataType.EmailAddress) => "email",
                nameof(DataType.PhoneNumber) => "tel",
                nameof(DataType.Date) => "date",
                nameof(DataType.Time) => "time",
                _ => System.Type.GetTypeCode(expression.Metadata.UnderlyingOrModelType) switch
                {
                    TypeCode.Int32 or TypeCode.Int64 or TypeCode.Decimal => "number",
                    TypeCode.DateTime => "date",
                    _ => "text"
                }
            };
        }
    }
}
