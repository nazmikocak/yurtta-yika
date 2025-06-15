using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A white box with an optional title; <c>app-card-actions</c> inside it goes to the right of the title.
    /// </summary>
    [HtmlTargetElement("app-card")]
    public sealed class CardTagHelper : TagHelper
    {
        public string? Title { get; set; }

        /// <summary>
        /// Removes the inner spacing, for a card that holds a table.
        /// </summary>
        public bool Flush { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var actions = new SlotContent();
            context.Items[typeof(SlotContent)] = actions;
            var content = await output.GetChildContentAsync();

            output.TagName = "section";
            output.AddClass("card", HtmlEncoder.Default);
            if (Flush)
            {
                output.AddClass("card--flush", HtmlEncoder.Default);
            }

            if (Title is not null || actions.Html is not null)
            {
                var header = Markup.Element("div", "card__header");
                header.InnerHtml.AppendHtml(Markup.Element("h2", text: Title));
                if (actions.Html is not null)
                {
                    var side = Markup.Element("div", "card__actions");
                    side.InnerHtml.AppendHtml(actions.Html);
                    header.InnerHtml.AppendHtml(side);
                }

                output.Content.AppendHtml(header);
            }

            output.Content.AppendHtml(content);
        }
    }
}
