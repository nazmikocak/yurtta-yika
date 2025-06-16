using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record MachineFaultResponseDto
    {
        public required Guid Id { get; init; }
        public required string MachineName { get; init; }
        public required MachineType MachineType { get; init; }
        public required string LaundryRoomName { get; init; }
        public required MachineProblem Problem { get; init; }
        public string? Description { get; init; }
        public required MachineFaultStatus Status { get; init; }
        public required string ReporterName { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? ResolvedAt { get; init; }
    }
}
