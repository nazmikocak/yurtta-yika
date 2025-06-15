using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class Machine : BaseEntity
    {
        public required Guid LaundryRoomId { get; set; }
        public required string Code { get; set; }
        public required MachineType Type { get; set; }
        public MachineStatus Status { get; set; }
        public string? BrandModel { get; set; }
        public byte? CapacityKg { get; set; }
        public string? Note { get; set; }
        public byte ColumnIndex { get; set; }
        public byte RowIndex { get; set; }
        public byte StackLevel { get; set; }
        public LaundryRoom? LaundryRoom { get; set; }
    }
}
