using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Shows a person with initials, or a thing with an icon, next to a name and a second line.
    /// </summary>
    [HtmlTargetElement("app-avatar", Attributes = "name", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class AvatarTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        public string? Detail { get; set; }

        /// <summary>
        /// Replaces the initials with an icon.
        /// </summary>
        public string? Icon { get; set; }

        public Tone Tone { get; set; } = Tone.Primary;


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "identity");
            output.Content.AppendHtml(Icon is null ? Markup.Avatar(Name) : Markup.IconTile(Icon, Tone));

            var text = Markup.Element("span");
            text.InnerHtml.AppendHtml(Markup.Element("span", "identity__name", Name));
            if (!string.IsNullOrEmpty(Detail))
            {
                text.InnerHtml.AppendHtml(Markup.Element("span", "identity__detail", Detail));
            }

            output.Content.AppendHtml(text);
        }
    }
}
