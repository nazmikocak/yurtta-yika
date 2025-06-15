using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Shows one of several panels; the first tab is open at the start.
    /// </summary>
    [HtmlTargetElement("app-tabs", Attributes = "id,label")]
    public sealed class TabsTagHelper : TagHelper
    {
        public string Id { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var tabs = new TabList();
            context.Items[typeof(TabList)] = tabs;
            await output.GetChildContentAsync();

            output.TagName = "div";
            output.Attributes.SetAttribute("id", Id);
            output.Attributes.SetAttribute("data-tabs", string.Empty);

            var list = Markup.Element("div", "tabs__list");
            list.Attributes["role"] = "tablist";
            list.Attributes["aria-label"] = Label;
            output.Content.AppendHtml(list);

            for (var index = 0; index < tabs.Items.Count; index++)
            {
                var (title, content) = tabs.Items[index];
                var isOpen = index.Equals(0);

                var tab = Markup.Element("button", "tabs__tab", title);
                tab.Attributes["type"] = "button";
                tab.Attributes["role"] = "tab";
                tab.Attributes["id"] = $"{Id}-tab-{index}";
                tab.Attributes["aria-controls"] = $"{Id}-panel-{index}";
                tab.Attributes["aria-selected"] = isOpen ? "true" : "false";
                tab.Attributes["tabindex"] = isOpen ? "0" : "-1";
                list.InnerHtml.AppendHtml(tab);

                var panel = Markup.Element("div", "tabs__panel");
                panel.Attributes["role"] = "tabpanel";
                panel.Attributes["id"] = $"{Id}-panel-{index}";
                panel.Attributes["aria-labelledby"] = $"{Id}-tab-{index}";
                panel.InnerHtml.AppendHtml(content);
                if (!isOpen)
                {
                    panel.Attributes["hidden"] = "hidden";
                }

                output.Content.AppendHtml(panel);
            }
        }
    }


    [HtmlTargetElement("app-tab", ParentTag = "app-tabs", Attributes = "title")]
    public sealed class TabTagHelper : TagHelper
    {
        public string Title { get; set; } = string.Empty;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            ((TabList)context.Items[typeof(TabList)]).Items.Add((Title, content));
            output.SuppressOutput();
        }
    }


    public sealed class TabList
    {
        public List<(string Title, IHtmlContent Content)> Items { get; } = [];
    }
}
