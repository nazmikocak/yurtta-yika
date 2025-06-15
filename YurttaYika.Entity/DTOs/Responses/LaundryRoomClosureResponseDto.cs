namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LaundryRoomClosureResponseDto
    {
        public required Guid Id { get; init; }
        public required DateOnly ClosedOn { get; init; }
        public required string Reason { get; init; }
    }
}
