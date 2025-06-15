using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record StudentMembershipFilterRequestDto : PaginationRequestDto
    {
        public StudentStatus? Status { get; init; }

        [StringLength(8, ErrorMessage = "Kat en fazla 8 karakter olabilir.")]
        public string? Floor { get; init; }

        [Range(1, 365, ErrorMessage = "Kayıt tarihi aralığı geçersiz.")]
        public int? CreatedInDays { get; init; }
    }
}
