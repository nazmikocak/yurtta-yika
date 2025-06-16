using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ContactMessageResponseDto
    {
        public required Guid Id { get; init; }
        public required ContactTopic Topic { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public string? DormitoryName { get; init; }
        public string? Location { get; init; }
        public required string Message { get; init; }
        public required bool IsRead { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
