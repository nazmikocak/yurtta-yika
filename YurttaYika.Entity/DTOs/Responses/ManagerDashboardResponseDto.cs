namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record ManagerDashboardResponseDto
    {
        public required string DormitoryName { get; init; }
        public required int TodayAppointmentCount { get; init; }
        public required int LastWeekAppointmentCount { get; init; }
        public required int PendingStudentCount { get; init; }
        public required int MachineCount { get; init; }
        public required int FaultyMachineCount { get; init; }
        public required int MaintenanceMachineCount { get; init; }
        public required int BusyMachineCount { get; init; }
        public required int IdleMachineCount { get; init; }
        public required int NoShowCount { get; init; }
        public required int LastWeekNoShowCount { get; init; }
        public required IReadOnlyList<HourlyAppointmentResponseDto> HourlyAppointments { get; init; }
        public required IReadOnlyList<AppointmentResponseDto> NextAppointments { get; init; }
        public required IReadOnlyList<StudentMembershipResponseDto> PendingStudents { get; init; }
    }
}
