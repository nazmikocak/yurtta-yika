using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.Models
{
    public sealed class MachineFault : BaseEntity
    {
        public required Guid MachineId { get; set; }
        public required Guid ReportedById { get; set; }
        public required MachineProblem Problem { get; set; }
        public string? Description { get; set; }
        public MachineFaultStatus Status { get; set; }
        public Guid? ResolvedById { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public Machine? Machine { get; set; }
        public User? ReportedBy { get; set; }
    }
}
