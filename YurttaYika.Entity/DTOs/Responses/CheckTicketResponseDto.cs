using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record CheckTicketResponseDto
    {
        public required TicketState State { get; init; }
        public required AppointmentResponseDto Appointment { get; init; }
    }
}
