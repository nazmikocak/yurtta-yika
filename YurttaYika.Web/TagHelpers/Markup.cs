using System.Globalization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Small HTML parts that more than one component draws.
    /// </summary>
    public static class Markup
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");


        public static string ToneClass(Tone tone)
            => $"tone-{tone.ToString().ToLowerInvariant()}";


        /// <summary>
        /// Creates an element with an optional encoded text.
        /// </summary>
        public static TagBuilder Element(string name, string? cssClass = null, string? text = null)
        {
            var element = new TagBuilder(name);
            if (cssClass is not null)
            {
                element.Attributes["class"] = cssClass;
            }

            if (text is not null)
            {
                element.InnerHtml.Append(text);
            }

            return element;
        }


        /// <summary>
        /// Draws one symbol of <c>wwwroot/img/icons.svg</c>. It is hidden from screen readers; the text beside it speaks.
        /// </summary>
        public static IHtmlContent Icon(string name)
        {
            var svg = Element("svg", "icon");
            svg.Attributes["aria-hidden"] = "true";

            var use = new TagBuilder("use");
            use.Attributes["href"] = $"/img/icons.svg#{name}";
            svg.InnerHtml.AppendHtml(use);

            return svg;
        }


        /// <summary>
        /// Draws an icon on a colored square.
        /// </summary>
        public static IHtmlContent IconTile(string name, Tone tone, bool large = false)
        {
            var tile = Element("span", $"icon-tile {(large ? "icon-tile--large " : string.Empty)}{ToneClass(tone)}");
            tile.InnerHtml.AppendHtml(Icon(name));
            return tile;
        }


        /// <summary>
        /// Draws the initials of a person. The color depends only on the name, so a person looks the same on every page.
        /// </summary>
        /// <remarks><c>elements.js</c> repeats this calculation for rows drawn in the browser.</remarks>
        public static IHtmlContent Avatar(string name)
        {
            var initials = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(word => word[..1].ToUpper(Turkish));
            var tone = (Tone)(name.Sum(letter => letter) % 6);

            var avatar = Element("span", $"avatar {ToneClass(tone)}", string.Concat(initials));
            avatar.Attributes["aria-hidden"] = "true";
            return avatar;
        }
    }
}
