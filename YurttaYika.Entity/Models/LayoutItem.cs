using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class LayoutItem : BaseEntity
    {
        public required Guid LaundryRoomId { get; set; }
        public required LayoutItemType Type { get; set; }
        public byte? ColumnIndex { get; set; }
        public byte? RowIndex { get; set; }
        public LayoutWall? Wall { get; set; }
        public byte? WallIndex { get; set; }
    }
}
