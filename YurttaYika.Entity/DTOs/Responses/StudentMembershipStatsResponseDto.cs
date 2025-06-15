namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record StudentMembershipStatsResponseDto
    {
        public required int TotalCount { get; init; }
        public required int ApprovedCount { get; init; }
        public required int PendingCount { get; init; }
        public required int BlockedCount { get; init; }
    }
}
