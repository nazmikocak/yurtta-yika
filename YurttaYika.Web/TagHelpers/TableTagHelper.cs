using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// A table whose rows are written in the view. On phones each row becomes a small card, so cells need
    /// <c>data-label</c>.
    /// </summary>
    [HtmlTargetElement("app-table", Attributes = "label")]
    public sealed class TableTagHelper : TagHelper
    {
        public string Label { get; set; } = string.Empty;


        /// <inheritdoc />
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var content = await output.GetChildContentAsync();
            var table = Markup.Element("table", "table");
            table.Attributes["aria-label"] = Label;
            table.InnerHtml.AppendHtml(content);

            output.TagName = "div";
            output.Attributes.SetAttribute("class", "table-scroll");
            output.Content.AppendHtml(table);
        }
    }
}
