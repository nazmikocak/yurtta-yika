namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record SuperAdminDashboardResponseDto
    {
        public required int DormitoryCount { get; init; }
        public required int StudentCount { get; init; }
        public required int MachineCount { get; init; }
        public required int MonthlyAppointmentCount { get; init; }
        public required int UnmanagedDormitoryCount { get; init; }
        public required int PendingInvitationCount { get; init; }
        public required int FaultyMachineCount { get; init; }
        public required int UnreadMessageCount { get; init; }
        public required IReadOnlyList<TopDormitoryResponseDto> TopDormitories { get; init; }
    }
}
