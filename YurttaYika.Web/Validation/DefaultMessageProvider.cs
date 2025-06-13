using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace YurttaYika.Web.Validation;

/// <summary>
/// Gives a Turkish text to required fields whose rule has no message, including the ones ASP.NET Core adds itself.
/// </summary>
public sealed class DefaultMessageProvider : IValidationMetadataProvider
{
    /// <inheritdoc />
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        var rules = context.ValidationMetadata.ValidatorMetadata;
        var type = context.Key.ModelType;

        // Without this rule ASP.NET Core writes its own English message for numbers and dates.
        if (type.IsValueType && Nullable.GetUnderlyingType(type) is null && !rules.OfType<RequiredAttribute>().Any())
        {
            rules.Add(new RequiredAttribute());
        }

        foreach (var rule in rules.OfType<RequiredAttribute>())
        {
            if (rule.ErrorMessage is null && rule.ErrorMessageResourceName is null)
            {
                rule.ErrorMessage = "Bu alan zorunludur.";
            }
        }
    }
}
