namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LayoutResponseDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required int ColumnCount { get; init; }
        public required int RowCount { get; init; }
        public required List<MachineResponseDto> Machines { get; init; }
        public required List<LayoutItemResponseDto> Items { get; init; }
    }
}
