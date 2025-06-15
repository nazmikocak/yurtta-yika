namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LaundryRoomResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required bool IsActive { get; init; }
        public required int ColumnCount { get; init; }
        public required int RowCount { get; init; }
        public required int WashingMachineCount { get; init; }
        public required int DryingMachineCount { get; init; }
        public required int WashDurationMinutes { get; init; }
        public required int DryDurationMinutes { get; init; }
        public TimeOnly? TodayOpensAt { get; init; }
        public TimeOnly? TodayClosesAt { get; init; }
    }
}
