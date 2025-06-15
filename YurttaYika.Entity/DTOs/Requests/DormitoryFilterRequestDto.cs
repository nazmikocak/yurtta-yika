using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record DormitoryFilterRequestDto : PaginationRequestDto
    {
        public Guid? CityId { get; init; }
        public Guid? DistrictId { get; init; }
        public DormitoryStatus? Status { get; init; }
    }
}
