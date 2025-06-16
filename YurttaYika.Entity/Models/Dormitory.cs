using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class Dormitory : BaseEntity
    {
        public Guid DistrictId { get; set; }
        public required string Name { get; set; }
        public string Address { get; set; } = string.Empty;
        public string CardPrefix { get; set; } = string.Empty;
        public DormitoryStatus Status { get; set; }
        public byte NoShowLimit { get; set; }
        public byte BlockDays { get; set; }
        public int StudentCount { get; set; }
        public int LaundryRoomCount { get; set; }
        public int MachineCount { get; set; }
        public int FaultyMachineCount { get; set; }
        public int MonthlyAppointmentCount { get; set; }
        public District? District { get; set; }
        public User? Manager { get; set; }
    }
}
