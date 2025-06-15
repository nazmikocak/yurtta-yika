namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AvailabilityResponseDto
    {
        public required DateOnly Date { get; init; }
        public required List<AvailableDayResponseDto> Days { get; init; }
        public required List<AvailableSlotResponseDto> Slots { get; init; }
    }
}
