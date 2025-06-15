using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// One line of <c>app-menu</c>: a link with <c>href</c>, otherwise a button.
    /// </summary>
    [HtmlTargetElement("app-menu-item", Attributes = "icon")]
    public sealed class MenuItemTagHelper : TagHelper
    {
        public string Icon { get; set; } = string.Empty;
        public string? Href { get; set; }
        public bool Danger { get; set; }
        public bool Submit { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = Href is null ? "button" : "a";
            output.Attributes.SetAttribute(Href is null ? "type" : "href", Href ?? (Submit ? "submit" : "button"));
            output.AddClass("menu__item", HtmlEncoder.Default);
            if (Danger)
            {
                output.AddClass("menu__item--danger", HtmlEncoder.Default);
            }

            output.Content.AppendHtml(Markup.Icon(Icon));
            output.Content.AppendHtml(content);
        }
    }
}
