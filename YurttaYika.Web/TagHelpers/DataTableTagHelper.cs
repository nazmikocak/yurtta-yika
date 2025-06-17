using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// The frame of a management list: title, record count, page size, export menu, table and pagination.
    /// </summary>
    /// <remarks>The rows come from the server; <c>createTable</c> in <c>data-table.js</c> gets the columns from the page.</remarks>
    [HtmlTargetElement("app-data-table", Attributes = "id,title")]
    public sealed class DataTableTagHelper : TagHelper
    {
        private static readonly (string Action, string Icon, string Text)[] ExportChoices =
        [
            ("print", "print", "Yazdır"),
            ("csv", "file", "Excel (CSV)"),
            ("copy", "copy", "Kopyala")
        ];


        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool Export { get; set; } = true;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var actions = await output.GetChildContentAsync();

            output.TagName = "section";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("id", Id);
            output.Attributes.SetAttribute("class", "card card--flush");

            var heading = Markup.Element("div", "card__title");
            heading.InnerHtml.AppendHtml(Markup.Element("h2", text: Title));
            var count = Markup.Element("span", $"badge {Markup.ToneClass(Tone.Primary)}");
            count.Attributes["data-table-count"] = string.Empty;
            count.Attributes["aria-live"] = "polite";
            heading.InnerHtml.AppendHtml(count);

            var side = Markup.Element("div", "card__actions");
            side.InnerHtml.AppendHtml(CreatePageSizes());
            if (Export)
            {
                side.InnerHtml.AppendHtml(CreateExportMenu());
            }

            side.InnerHtml.AppendHtml(actions);

            var header = Markup.Element("div", "card__header");
            header.InnerHtml.AppendHtml(heading);
            header.InnerHtml.AppendHtml(side);

            var table = Markup.Element("table", "table");
            table.Attributes["aria-label"] = Title;
            var scroll = Markup.Element("div", "table-scroll");
            scroll.InnerHtml.AppendHtml(table);

            var pagination = Markup.Element("nav", "pagination");
            pagination.Attributes["aria-label"] = "Sayfalar";

            output.Content.AppendHtml(header);
            output.Content.AppendHtml(scroll);
            output.Content.AppendHtml(pagination);
        }


        private static TagBuilder CreatePageSizes()
        {
            var select = Markup.Element("select", "field__control field__control--small");
            select.Attributes["name"] = "pageSize";
            select.Attributes["data-table-size"] = string.Empty;
            select.Attributes["aria-label"] = "Sayfa Boyutu";

            foreach (var size in new[] { "10", "25", "50" })
            {
                var option = Markup.Element("option", text: $"{size} Kayıt");
                option.Attributes["value"] = size;
                select.InnerHtml.AppendHtml(option);
            }

            return select;
        }


        private static TagBuilder CreateExportMenu()
        {
            var button = Markup.Element("button", "button button--secondary button--small");
            button.Attributes["type"] = "button";
            button.Attributes["aria-expanded"] = "false";
            button.InnerHtml.AppendHtml(Markup.Icon("download"));
            button.InnerHtml.Append("Dışa Aktar");

            var panel = Markup.Element("div", "menu__panel");
            panel.Attributes["hidden"] = "hidden";

            foreach (var (action, icon, text) in ExportChoices)
            {
                var item = Markup.Element("button", "menu__item");
                item.Attributes["type"] = "button";
                item.Attributes["data-table-export"] = action;
                item.InnerHtml.AppendHtml(Markup.Icon(icon));
                item.InnerHtml.Append(text);
                panel.InnerHtml.AppendHtml(item);
            }

            var menu = Markup.Element("div", "menu");
            menu.Attributes["data-menu"] = string.Empty;
            menu.InnerHtml.AppendHtml(button);
            menu.InnerHtml.AppendHtml(panel);
            return menu;
        }
    }
}
