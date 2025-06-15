namespace YurttaYika.Entity.Models
{
    public sealed class Attendant : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool HasJoined { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string CardPrefix { get; set; } = string.Empty;
        public int CardNumber { get; set; }
        public string CardKey { get; set; } = string.Empty;
        public Guid DormitoryId { get; set; }
        public string DormitoryName { get; set; } = string.Empty;
    }
}
