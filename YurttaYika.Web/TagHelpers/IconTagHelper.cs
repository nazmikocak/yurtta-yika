using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// <c>&lt;app-icon name="washer" /&gt;</c>. With a tone the icon stands on a colored square.
    /// </summary>
    [HtmlTargetElement("app-icon", Attributes = "name", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class IconTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public Tone Tone { get; set; }
        public bool Large { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = null;
            output.Content.SetHtmlContent(context.AllAttributes.ContainsName("tone") ? Markup.IconTile(Name, Tone, Large) : Markup.Icon(Name));
        }
    }
}
