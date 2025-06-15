using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A button that opens a small panel: the account menu, the announcements or the export choices.
    /// </summary>
    [HtmlTargetElement("app-menu", Attributes = "label,icon")]
    public sealed class MenuTagHelper : TagHelper
    {
        public string Label { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        /// <summary>
        /// Writes the label on the button instead of showing only the icon.
        /// </summary>
        public bool ShowLabel { get; set; }

        /// <summary>
        /// The number on the icon; nothing is shown for zero.
        /// </summary>
        public int Count { get; set; }

        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public bool Wide { get; set; }


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();

            output.TagName = "div";
            output.Attributes.SetAttribute("class", "menu");
            output.Attributes.SetAttribute("data-menu", string.Empty);

            var button = Markup.Element("button", ShowLabel ? "button button--secondary button--small" : "icon-button");
            button.Attributes["type"] = "button";
            button.Attributes["aria-expanded"] = "false";
            button.InnerHtml.AppendHtml(Markup.Icon(Icon));

            if (ShowLabel)
            {
                button.InnerHtml.Append(Label);
            }
            else
            {
                button.Attributes["aria-label"] = Count > 0 ? $"{Label}, {Count} yeni" : Label;
            }

            if (Count > 0)
            {
                var count = Markup.Element("span", "icon-button__count", Count.ToString());
                count.Attributes["aria-hidden"] = "true";
                button.InnerHtml.AppendHtml(count);
            }

            var panel = Markup.Element("div", Wide ? "menu__panel menu__panel--wide" : "menu__panel");
            panel.Attributes["hidden"] = "hidden";

            if (Title is not null)
            {
                var header = Markup.Element("div", "menu__header", Title);
                if (Subtitle is not null)
                {
                    header.InnerHtml.AppendHtml(Markup.Element("small", text: Subtitle));
                }

                panel.InnerHtml.AppendHtml(header);
            }

            panel.InnerHtml.AppendHtml(content);
            output.Content.AppendHtml(button);
            output.Content.AppendHtml(panel);
        }
    }
}
