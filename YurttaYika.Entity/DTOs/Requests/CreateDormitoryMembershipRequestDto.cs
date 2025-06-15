using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public record CreateDormitoryMembershipRequestDto
    {
        [Display(Name = "Yurt")]
        [Required(ErrorMessage = "Yurdunuzu seçin.")]
        public Guid? DormitoryId { get; init; }

        [Display(Name = "Oda Numarası")]
        [Required(ErrorMessage = "Oda numaranızı girin.")]
        [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
        public string RoomNumber { get; init; } = string.Empty;

        [Display(Name = "T.C. Kimlik Numarası")]
        [RegularExpression("[1-9][0-9]{10}", ErrorMessage = "Geçerli bir T.C. kimlik numarası girin.")]
        public string? NationalId { get; init; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için aydınlatma metnini okuyun.")]
        public bool IsPrivacyNoticeRead { get; init; }
    }
}
