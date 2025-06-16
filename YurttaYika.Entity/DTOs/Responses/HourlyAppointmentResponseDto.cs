namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record HourlyAppointmentResponseDto
    {
        public required int Hour { get; init; }
        public required int WashingCount { get; init; }
        public required int DryingCount { get; init; }
    }
}
