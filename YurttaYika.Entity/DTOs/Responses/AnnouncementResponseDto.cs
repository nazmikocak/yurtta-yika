using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AnnouncementResponseDto
    {
        public required Guid Id { get; init; }
        public required string Title { get; init; }
        public required string Body { get; init; }
        public required DateTime StartsAt { get; init; }
        public required DateTime EndsAt { get; init; }
        public required bool SendsEmail { get; init; }
        public required AnnouncementStatus Status { get; init; }
        public required int ReadCount { get; init; }
        public required int AudienceCount { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
