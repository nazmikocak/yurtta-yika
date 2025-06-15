using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Danger
    }


    /// <summary>
    /// The only button of the application. With <c>href</c> it becomes a link that looks the same.
    /// </summary>
    [HtmlTargetElement("app-button")]
    public sealed class ButtonTagHelper : TagHelper
    {
        public ButtonVariant Variant { get; set; }
        public string Type { get; set; } = "button";
        public string? Href { get; set; }
        public string? Icon { get; set; }
        public bool Small { get; set; }
        public bool Wide { get; set; }
        public bool Disabled { get; set; }

        /// <summary>
        /// The text shown while the request runs; "Kaydediliyor" when it is not given.
        /// </summary>
        public string? LoadingText { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = Href is null ? "button" : "a";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.AddClass("button", HtmlEncoder.Default);

            if (!Variant.Equals(ButtonVariant.Primary))
            {
                output.AddClass($"button--{Variant.ToString().ToLowerInvariant()}", HtmlEncoder.Default);
            }

            if (Small)
            {
                output.AddClass("button--small", HtmlEncoder.Default);
            }

            if (Wide)
            {
                output.AddClass("button--wide", HtmlEncoder.Default);
            }

            if (Href is not null)
            {
                output.Attributes.SetAttribute("href", Href);
            }
            else
            {
                output.Attributes.SetAttribute("type", Type);
                if (Disabled)
                {
                    output.Attributes.SetAttribute("disabled", "disabled");
                }
            }

            if (LoadingText is not null)
            {
                output.Attributes.SetAttribute("data-loading-text", LoadingText);
            }

            if (Icon is not null)
            {
                output.Content.AppendHtml(Markup.Icon(Icon));
            }

            output.Content.AppendHtml(content);
        }
    }
}
