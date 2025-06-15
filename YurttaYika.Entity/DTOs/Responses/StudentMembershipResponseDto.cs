using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record StudentMembershipResponseDto
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required StudentStatus Status { get; init; }
        public required bool IsEmailVerified { get; init; }
        public string? NationalIdLastTwo { get; init; }
        public string? RoomNumber { get; init; }
        public string? RequestedRoomNumber { get; init; }
        public DateTime? BlockedUntil { get; init; }
        public required DateTime AppliedAt { get; init; }
        public string? ReviewerName { get; init; }
        public required int MonthlyAppointmentCount { get; init; }
        public required int TotalAppointmentCount { get; init; }
        public required int CompletedAppointmentCount { get; init; }
        public required int NoShowCount { get; init; }
    }
}
