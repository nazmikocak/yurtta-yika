namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record BookingResponseDto
    {
        public required bool IsApproved { get; init; }
        public DateTime? BlockedUntil { get; init; }
        public required List<AppointmentResponseDto> MissedAppointments { get; init; }
        public required List<LaundryRoomResponseDto> LaundryRooms { get; init; }
    }
}
