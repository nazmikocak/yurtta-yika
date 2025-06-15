using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// The title of a page, with a link to the page above it; buttons are written as content.
    /// </summary>
    [HtmlTargetElement("app-page-header", Attributes = "title")]
    public sealed class PageHeaderTagHelper : TagHelper
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ParentTitle { get; set; }
        public string? ParentHref { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var actions = await output.GetChildContentAsync();
            var text = Markup.Element("div", "page-header__text");

            if (ParentTitle is not null)
            {
                var parent = Markup.Element("a", "page-header__parent");
                parent.Attributes["href"] = ParentHref;
                parent.InnerHtml.AppendHtml(Markup.Icon("arrow-left"));
                parent.InnerHtml.Append(ParentTitle);
                text.InnerHtml.AppendHtml(parent);
            }

            text.InnerHtml.AppendHtml(Markup.Element("h1", text: Title));
            if (Description is not null)
            {
                text.InnerHtml.AppendHtml(Markup.Element("p", text: Description));
            }

            output.TagName = "header";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "page-header");
            output.Content.AppendHtml(text);

            if (!actions.IsEmptyOrWhiteSpace)
            {
                var side = Markup.Element("div", "row");
                side.InnerHtml.AppendHtml(actions);
                output.Content.AppendHtml(side);
            }
        }
    }
}
