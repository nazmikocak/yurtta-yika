namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record TicketResponseDto
    {
        public required AppointmentResponseDto Appointment { get; init; }
        public required string QrCode { get; init; }
    }
}
