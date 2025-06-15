namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AvailableSlotResponseDto
    {
        public required DateTime StartsAt { get; init; }
        public required DateTime EndsAt { get; init; }
        public required DateTime CancelUntil { get; init; }
        public required bool CanCancel { get; init; }
        public required DateTime CheckInOpensAt { get; init; }
        public required DateTime CheckInClosesAt { get; init; }
        public DateTime? DryingStartsAt { get; init; }
        public required List<Guid> WashingMachineIds { get; init; }
        public required List<Guid> DryingMachineIds { get; init; }
    }
}
