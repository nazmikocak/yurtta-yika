using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Moves its content to a fixed place of the surrounding component: the header of a card or the footer of a modal.
    /// </summary>
    [HtmlTargetElement("app-card-actions", ParentTag = "app-card")]
    [HtmlTargetElement("app-modal-footer", ParentTag = "app-modal")]
    public sealed class SlotTagHelper : TagHelper
    {
        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            if (context.Items.TryGetValue(typeof(SlotContent), out var slot))
            {
                ((SlotContent)slot).Html = content;
            }

            output.SuppressOutput();
        }
    }


    public sealed class SlotContent
    {
        public IHtmlContent? Html { get; set; }
    }
}
