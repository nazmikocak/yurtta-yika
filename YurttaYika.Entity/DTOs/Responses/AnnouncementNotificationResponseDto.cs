namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AnnouncementNotificationResponseDto
    {
        public required Guid Id { get; init; }
        public required string Title { get; init; }
        public required string Body { get; init; }
        public string? DormitoryName { get; init; }
        public required DateTime StartsAt { get; init; }
        public required bool IsRead { get; init; }
    }
}
