namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record CreatedAppointmentResponseDto
    {
        public required List<Guid> Ids { get; init; }
        public required bool IsEmailSent { get; init; }
    }
}
