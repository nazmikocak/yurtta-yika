using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A window over the page. A button with <c>data-modal-open="{id}"</c> opens it and <c>data-modal-close</c> closes it.
    /// </summary>
    /// <remarks>It is a <c>dialog</c> element, so the browser keeps the focus inside and closes it with Escape.</remarks>
    [HtmlTargetElement("app-modal", Attributes = "id,title")]
    public sealed class ModalTagHelper : TagHelper
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public Tone Tone { get; set; } = Tone.Primary;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var footer = new SlotContent();
            context.Items[typeof(SlotContent)] = footer;
            var content = await output.GetChildContentAsync();

            output.TagName = "dialog";
            output.Attributes.SetAttribute("id", Id);
            output.Attributes.SetAttribute("aria-labelledby", $"{Id}-title");
            output.AddClass("modal", HtmlEncoder.Default);

            var header = Markup.Element("header", "modal__header");
            if (Icon is not null)
            {
                header.InnerHtml.AppendHtml(Markup.IconTile(Icon, Tone));
            }

            var title = Markup.Element("h2", text: Title);
            title.Attributes["id"] = $"{Id}-title";
            var text = Markup.Element("div");
            text.InnerHtml.AppendHtml(title);
            if (Description is not null)
            {
                text.InnerHtml.AppendHtml(Markup.Element("p", text: Description));
            }

            var close = Markup.Element("button", "icon-button icon-button--small");
            close.Attributes["type"] = "button";
            close.Attributes["aria-label"] = "Kapat";
            close.Attributes["data-modal-close"] = string.Empty;
            close.InnerHtml.AppendHtml(Markup.Icon("close"));

            header.InnerHtml.AppendHtml(text);
            header.InnerHtml.AppendHtml(close);

            var body = Markup.Element("div", "modal__body");
            body.InnerHtml.AppendHtml(content);

            var box = Markup.Element("div", "modal__box");
            box.InnerHtml.AppendHtml(header);
            box.InnerHtml.AppendHtml(body);

            if (footer.Html is not null)
            {
                var bottom = Markup.Element("footer", "modal__footer");
                bottom.InnerHtml.AppendHtml(footer.Html);
                box.InnerHtml.AppendHtml(bottom);
            }

            output.Content.AppendHtml(box);
        }
    }
}
