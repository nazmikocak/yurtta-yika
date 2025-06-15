using System.Globalization;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Page links for a list whose rows are written in the view. Lists filled by <c>data-table.js</c> draw their own.
    /// </summary>
    [HtmlTargetElement("app-pagination", Attributes = "page,page-size,total-count,href-format", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class PaginationTagHelper : TagHelper
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        /// <summary>
        /// The address of a page, where <c>{0}</c> is the page number: <c>?sayfa={0}</c>.
        /// </summary>
        public string HrefFormat { get; set; } = string.Empty;


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (TotalCount.Equals(0))
            {
                output.SuppressOutput();
                return;
            }

            output.TagName = "nav";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "pagination");
            output.Attributes.SetAttribute("aria-label", "Sayfalar");

            var pageCount = Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
            var first = ((Page - 1) * PageSize) + 1;
            var last = Math.Min(Page * PageSize, TotalCount);
            output.Content.AppendHtml(Markup.Element("span", text: $"{TotalCount} kayıttan {first} – {last} arası gösteriliyor"));

            if (pageCount.Equals(1))
            {
                return;
            }

            var list = Markup.Element("ul");
            var previous = 0;
            foreach (var number in Enumerable.Range(1, pageCount).Where(number => number.Equals(1) || number.Equals(pageCount) || Math.Abs(number - Page) <= 1))
            {
                if (number - previous > 1)
                {
                    list.InnerHtml.AppendHtml(Markup.Element("li", "pagination__gap", "…"));
                }

                var link = Markup.Element("a", "pagination__page", number.ToString(CultureInfo.InvariantCulture));
                link.Attributes["href"] = string.Format(CultureInfo.InvariantCulture, HrefFormat, number);
                link.Attributes["aria-label"] = $"{number}. sayfa";
                if (number.Equals(Page))
                {
                    link.Attributes["aria-current"] = "page";
                }

                var item = Markup.Element("li");
                item.InnerHtml.AppendHtml(link);
                list.InnerHtml.AppendHtml(item);
                previous = number;
            }

            output.Content.AppendHtml(list);
        }
    }
}
