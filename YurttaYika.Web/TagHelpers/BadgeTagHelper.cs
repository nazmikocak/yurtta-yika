using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A short status word on a colored background.
    /// </summary>
    [HtmlTargetElement("app-badge")]
    public sealed class BadgeTagHelper : TagHelper
    {
        public Tone Tone { get; set; } = Tone.Neutral;


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.AddClass("badge", HtmlEncoder.Default);
            output.AddClass(Markup.ToneClass(Tone), HtmlEncoder.Default);
        }
    }
}
