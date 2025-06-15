using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Responses
{
    public sealed record LayoutItemResponseDto
    {
        public required LayoutItemType Type { get; init; }
        public int? ColumnIndex { get; init; }
        public int? RowIndex { get; init; }
        public LayoutWall? Wall { get; init; }
        public int? WallIndex { get; init; }
    }
}
