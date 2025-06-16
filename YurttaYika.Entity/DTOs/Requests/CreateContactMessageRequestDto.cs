using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateContactMessageRequestDto
    {
        [Display(Name = "Konu")]
        [Required(ErrorMessage = "Mesajınızın konusunu seçin.")]
        public ContactTopic? Topic { get; init; }

        [Display(Name = "Yurt Adı")]
        [StringLength(150, ErrorMessage = "Yurt adı en fazla 150 karakter olabilir.")]
        public string? DormitoryName { get; init; }

        [Display(Name = "İl ve İlçe")]
        [StringLength(100, ErrorMessage = "İl ve ilçe en fazla 100 karakter olabilir.")]
        public string? Location { get; init; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Adınızı ve soyadınızı girin.")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; init; } = string.Empty;

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Mesajınız")]
        [Required(ErrorMessage = "Mesajınızı yazın.")]
        [StringLength(1000, ErrorMessage = "Mesaj en fazla 1000 karakter olabilir.")]
        public string Message { get; init; } = string.Empty;
    }
}
