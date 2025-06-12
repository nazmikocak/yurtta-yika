using System.Text.Json.Serialization;

namespace YurttaYika.Entity.DTOs.Responses;

public sealed record ApiErrorDto
{
    public required string Code { get; init; }
    public required string Message { get; init; }

    /// <summary>
    /// Validation messages by field name in camelCase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? Details { get; init; }

    /// <summary>
    /// The full exception text; filled only in the Development environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Debug { get; init; }
}
