using Microsoft.AspNetCore.Razor.TagHelpers;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Sign-in button of Google or Microsoft with the look the provider asks for.
    /// </summary>
    [HtmlTargetElement("app-provider-button", Attributes = "provider,href", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class ProviderButtonTagHelper : TagHelper
    {
        public ExternalProvider Provider { get; set; }
        public string Href { get; set; } = string.Empty;


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "a";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "button button--provider");
            output.Attributes.SetAttribute("href", Href);
            output.Attributes.SetAttribute("aria-label", $"{Provider} ile giriş yap");

            var logo = Markup.Element("img");
            logo.TagRenderMode = Microsoft.AspNetCore.Mvc.Rendering.TagRenderMode.SelfClosing;
            logo.Attributes["src"] = $"/img/{Provider.ToString().ToLowerInvariant()}.svg";
            logo.Attributes["alt"] = string.Empty;
            logo.Attributes["width"] = "20";
            logo.Attributes["height"] = "20";

            output.Content.AppendHtml(logo);
            output.Content.Append(Provider.ToString());
        }
    }
}
