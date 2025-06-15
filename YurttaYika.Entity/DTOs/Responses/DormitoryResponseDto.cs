using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record DormitoryResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required Guid CityId { get; init; }
        public required string CityName { get; init; }
        public required Guid DistrictId { get; init; }
        public required string DistrictName { get; init; }
        public required string Address { get; init; }
        public required string CardPrefix { get; init; }
        public required DormitoryStatus Status { get; init; }
        public required int StudentCount { get; init; }
        public required int LaundryRoomCount { get; init; }
        public required int MachineCount { get; init; }
        public required DateTime CreatedAt { get; init; }
        public ManagerResponseDto? Manager { get; init; }
    }
}
