namespace YurttaYika.Entity.Models
{
    public sealed class District : BaseEntity
    {
        public Guid CityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public City? City { get; set; }
    }
}
