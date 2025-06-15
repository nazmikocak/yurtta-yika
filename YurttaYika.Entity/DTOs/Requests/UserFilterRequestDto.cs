using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UserFilterRequestDto : PaginationRequestDto
    {
        public UserRole? Role { get; init; }
        public Guid? DormitoryId { get; init; }
        public bool? IsActive { get; init; }
    }
}
