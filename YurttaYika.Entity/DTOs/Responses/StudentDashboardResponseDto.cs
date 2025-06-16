namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record StudentDashboardResponseDto
    {
        public required string FirstName { get; init; }
        public DormitoryMembershipResponseDto? Membership { get; init; }
        public AppointmentResponseDto? NextAppointment { get; init; }
        public AnnouncementNotificationResponseDto? LastAnnouncement { get; init; }
        public int WashingMachineCount { get; init; }
        public int IdleWashingMachineCount { get; init; }
        public int DryingMachineCount { get; init; }
        public int IdleDryingMachineCount { get; init; }
    }
}
