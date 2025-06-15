namespace YurttaYika.Entity.Models
{
    public sealed class District : BaseEntity
    {
        public required Guid CityId { get; set; }
        public required string Name { get; set; }
        public City? City { get; set; }
    }
}
