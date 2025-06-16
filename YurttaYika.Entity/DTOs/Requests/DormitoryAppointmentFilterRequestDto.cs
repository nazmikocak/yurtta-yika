using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record DormitoryAppointmentFilterRequestDto : PaginationRequestDto
    {
        public Guid? LaundryRoomId { get; init; }
        public AppointmentPeriod? Period { get; init; }
        public AppointmentStatus? Status { get; init; }
    }
}
