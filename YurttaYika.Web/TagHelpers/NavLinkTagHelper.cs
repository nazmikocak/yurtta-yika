using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A link of the top bar or the side menu; marks itself when its page is open.
    /// </summary>
    [HtmlTargetElement("app-top-link", Attributes = "href,icon")]
    [HtmlTargetElement("app-side-link", Attributes = "href,icon")]
    public sealed class NavLinkTagHelper : TagHelper
    {
        public string Href { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int Count { get; set; }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            var isSide = context.TagName.Equals("app-side-link", StringComparison.OrdinalIgnoreCase);

            output.TagName = "a";
            output.Attributes.SetAttribute("class", isSide ? "side-menu__link" : "top-bar__link");
            output.Attributes.SetAttribute("href", Href);

            // The pages under an address keep its link marked; every address is under "/".
            var path = ViewContext.HttpContext.Request.Path;
            if (string.Equals(path, Href, StringComparison.OrdinalIgnoreCase)
                || (Href.StartsWith('/') && Href.Length > 1 && path.StartsWithSegments(Href, StringComparison.OrdinalIgnoreCase)))
            {
                output.Attributes.SetAttribute("aria-current", "page");
            }

            output.Content.AppendHtml(Markup.Icon(Icon));
            if (isSide)
            {
                var label = Markup.Element("span", "side-menu__label");
                label.InnerHtml.AppendHtml(content);
                output.Content.AppendHtml(label);
            }
            else
            {
                output.Content.AppendHtml(content);
            }

            if (isSide && Count > 0)
            {
                output.Content.AppendHtml(Markup.Element("span", "side-menu__count", Count.ToString()));
            }
        }
    }
}
