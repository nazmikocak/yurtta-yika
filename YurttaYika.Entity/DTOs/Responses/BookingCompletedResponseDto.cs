namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record BookingCompletedResponseDto
    {
        public required List<TicketResponseDto> Tickets { get; init; }
        public required bool IsEmailSent { get; init; }
    }
}
