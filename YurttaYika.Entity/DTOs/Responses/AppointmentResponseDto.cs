using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record AppointmentResponseDto
    {
        public required Guid Id { get; init; }
        public required DateTime StartsAt { get; init; }
        public required DateTime EndsAt { get; init; }
        public required DateTime CancelUntil { get; init; }
        public required DateTime CheckInOpensAt { get; init; }
        public required DateTime CheckInClosesAt { get; init; }
        public required bool CanCancel { get; init; }
        public required AppointmentStatus Status { get; init; }
        public required string MachineCode { get; init; }
        public required string MachineName { get; init; }
        public required MachineType MachineType { get; init; }
        public required string TicketCode { get; init; }
        public required string LaundryRoomName { get; init; }
        public required string DormitoryName { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public string? RoomNumber { get; init; }
        public DateTime? CheckedInAt { get; init; }
        public CancellationReason? CancellationReason { get; init; }
    }
}
