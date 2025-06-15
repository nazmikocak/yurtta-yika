using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DashboardResponseDto
    {
        public required string FirstName { get; init; }
        public required UserRole Role { get; init; }
        public DormitoryMembershipResponseDto? Membership { get; init; }
        public AppointmentResponseDto? NextAppointment { get; init; }
    }
}
