using Microsoft.AspNetCore.Razor.TagHelpers;

namespace YurttaYika.Web.TagHelpers
{
    /// <summary>
    /// Shows the steps of a flow and marks the finished ones.
    /// </summary>
    [HtmlTargetElement("app-stepper", Attributes = "steps,current", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class StepperTagHelper : TagHelper
    {
        public IReadOnlyList<string> Steps { get; set; } = [];

        /// <summary>
        /// The number of the current step, starting from 1.
        /// </summary>
        public int Current { get; set; }


        /// <inheritdoc />
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "ol";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "stepper");

            for (var number = 1; number <= Steps.Count; number++)
            {
                var step = Markup.Element("li", "stepper__step");
                step.InnerHtml.AppendHtml(Markup.Element("span", "stepper__number"));
                step.InnerHtml.AppendHtml(Markup.Element("span", text: Steps[number - 1]));

                if (number < Current)
                {
                    step.AddCssClass("stepper__step--done");
                    step.InnerHtml.AppendHtml(Markup.Element("span", "visually-hidden", "Tamamlandı"));
                }
                else if (number.Equals(Current))
                {
                    step.AddCssClass("stepper__step--current");
                    step.Attributes["aria-current"] = "step";
                }

                output.Content.AppendHtml(step);
            }
        }
    }
}
