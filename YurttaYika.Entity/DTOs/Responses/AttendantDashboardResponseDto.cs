namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AttendantDashboardResponseDto
    {
        public required string FirstName { get; init; }
        public required string DormitoryName { get; init; }
        public required int TodayAppointmentCount { get; init; }
        public required int CheckedInCount { get; init; }
        public required int FaultyMachineCount { get; init; }
        public required IReadOnlyList<AppointmentResponseDto> NextAppointments { get; init; }
    }
}
