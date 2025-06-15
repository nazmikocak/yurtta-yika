namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record StudentDashboardResponseDto
    {
        public required string FirstName { get; init; }
        public DormitoryMembershipResponseDto? Membership { get; init; }
        public AppointmentResponseDto? NextAppointment { get; init; }
    }
}
