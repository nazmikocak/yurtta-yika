namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record TopDormitoryResponseDto
    {
        public required string Name { get; init; }
        public required string CityName { get; init; }
        public required int MonthlyAppointmentCount { get; init; }
    }
}
