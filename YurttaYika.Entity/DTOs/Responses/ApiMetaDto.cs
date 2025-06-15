using System.Text.Json.Serialization;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ApiMetaDto
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Message { get; init; }

        public required DateTime Timestamp { get; init; }
        public required string TraceId { get; init; }


        public static ApiMetaDto Create(string traceId, string? message = null)
        {
            return new ApiMetaDto
            {
                Message = message,
                Timestamp = DateTime.UtcNow,
                TraceId = traceId
            };
        }
    }
}
