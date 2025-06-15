using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Stands in for a list without rows, or shows a single message; the next step is written as content.
    /// </summary>
    [HtmlTargetElement("app-empty", Attributes = "icon,title")]
    public sealed class EmptyTagHelper : TagHelper
    {
        public string Icon { get; set; } = string.Empty;
        public Tone Tone { get; set; } = Tone.Primary;
        public string Title { get; set; } = string.Empty;
        public string? Text { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "empty");
            output.Content.AppendHtml(Markup.IconTile(Icon, Tone, large: true));
            output.Content.AppendHtml(Markup.Element("h2", text: Title));

            if (Text is not null)
            {
                output.Content.AppendHtml(Markup.Element("p", text: Text));
            }

            output.Content.AppendHtml(content);
        }
    }
}
