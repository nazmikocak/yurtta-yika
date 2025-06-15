using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public record UpdateUserAccountRequestDto
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adınızı girin.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadınızı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;

        [Display(Name = "Duyuruları e-posta ile de al")]
        public bool ReceivesAnnouncementEmails { get; init; }
    }
}
