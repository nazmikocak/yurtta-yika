using System.Text.Json.Serialization;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ApiErrorDto
    {
        public required string Code { get; init; }
        public required string Message { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyDictionary<string, string[]>? Details { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Debug { get; init; }
    }
}
