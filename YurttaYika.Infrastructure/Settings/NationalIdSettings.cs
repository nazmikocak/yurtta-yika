using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Infrastructure.Settings;

public sealed class NationalIdSettings
{
    public const string SectionName = "NationalIdSettings";

    /// <summary>
    /// The secret key of the national id hashes: at least 32 random bytes in Base64.
    /// </summary>
    /// <remarks>Changing the key makes every stored hash useless.</remarks>
    [Required]
    [Base64String]
    [MinLength(44, ErrorMessage = "NationalIdSettings:HashKey must hold at least 32 bytes.")]
    public string HashKey { get; init; } = string.Empty;
}
