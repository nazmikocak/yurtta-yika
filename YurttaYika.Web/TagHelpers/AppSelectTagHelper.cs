using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A labelled drop-down list.
    /// </summary>
    [HtmlTargetElement("app-select", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class AppSelectTagHelper : FieldTagHelper
    {
        public AppSelectTagHelper(IHtmlGenerator generator) : base(generator)
        {
        }


        public IEnumerable<SelectListItem>? Items { get; set; }

        /// <summary>
        /// The first choice, which stands for no value.
        /// </summary>
        public string? Placeholder { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var attributes = TakeAttributes(output);
            attributes["class"] = "field__control";

            var control = For is null
                ? CreateSelect(attributes)
                : Generator.GenerateSelect(ViewContext, For.ModelExplorer, Placeholder, For.Name, Items ?? [], allowMultiple: false, attributes);

            var label = Markup.Element("label", "field__label", LabelText);
            label.Attributes["for"] = control.Attributes["id"];

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("field", HtmlEncoder.Default);
            output.Attributes.SetAttribute("data-field", string.Empty);
            output.Content.AppendHtml(label);
            output.Content.AppendHtml(control);
            AppendMessage(output, control);
        }


        private TagBuilder CreateSelect(Dictionary<string, object?> attributes)
        {
            var select = new TagBuilder("select");
            select.MergeAttributes(attributes);
            select.MergeAttribute("name", FieldName);
            select.MergeAttribute("id", FieldId);

            if (Placeholder is not null)
            {
                var empty = Markup.Element("option", text: Placeholder);
                empty.Attributes["value"] = string.Empty;
                select.InnerHtml.AppendHtml(empty);
            }

            foreach (var item in Items ?? [])
            {
                var option = Markup.Element("option", text: item.Text);
                option.Attributes["value"] = item.Value ?? item.Text;
                if (item.Selected)
                {
                    option.Attributes["selected"] = "selected";
                }

                select.InnerHtml.AppendHtml(option);
            }

            return select;
        }
    }
}
