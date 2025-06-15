namespace YurttaYika.Entity.Models
{
    public sealed class LaundryRoom : BaseEntity
    {
        public Guid DormitoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public byte ColumnCount { get; set; }
        public byte RowCount { get; set; }
        public short WashDurationMinutes { get; set; }
        public short DryDurationMinutes { get; set; }
        public byte MaxDaysAhead { get; set; }
        public byte DailyLimit { get; set; }
        public short CancelLimitMinutes { get; set; }
        public short CheckInBeforeMinutes { get; set; }
        public short CheckInAfterMinutes { get; set; }
        public int WashingMachineCount { get; set; }
        public int DryingMachineCount { get; set; }
        public TimeOnly? TodayOpensAt { get; set; }
        public TimeOnly? TodayClosesAt { get; set; }
    }
}
