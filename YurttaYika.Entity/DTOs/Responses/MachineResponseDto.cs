using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record MachineResponseDto
    {
        public required Guid Id { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
        public string? LaundryRoomName { get; init; }
        public required MachineType Type { get; init; }
        public required MachineStatus Status { get; init; }
        public string? BrandModel { get; init; }
        public int? CapacityKg { get; init; }
        public string? Note { get; init; }
        public required int ColumnIndex { get; init; }
        public required int RowIndex { get; init; }
        public required int StackLevel { get; init; }
    }
}
