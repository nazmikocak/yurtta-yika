namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AvailableDayResponseDto
    {
        public required DateOnly Date { get; init; }
        public required bool IsOpen { get; init; }
        public string? ClosureReason { get; init; }
    }
}
