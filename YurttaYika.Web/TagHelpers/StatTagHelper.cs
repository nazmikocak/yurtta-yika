using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// One number with its name and icon; several stand together inside <c>&lt;div class="stats"&gt;</c>.
    /// </summary>
    [HtmlTargetElement("app-stat", Attributes = "label,value,icon", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class StatTagHelper : TagHelper
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public Tone Tone { get; set; } = Tone.Primary;
        public string? Note { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "stat");
            output.Content.AppendHtml(Markup.Element("span", text: Label));
            output.Content.AppendHtml(Markup.IconTile(Icon, Tone));
            output.Content.AppendHtml(Markup.Element("span", "stat__value", Value));

            if (Note is not null)
            {
                output.Content.AppendHtml(Markup.Element("span", "stat__note", Note));
            }
        }
    }
}
