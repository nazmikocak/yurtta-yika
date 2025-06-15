using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record RegisterRequestDto
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adınızı girin.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadınızı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifrenizi girin.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string Password { get; init; } = string.Empty;

        [Display(Name = "Şifre Tekrarı")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifrenizi yeniden girin.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        public string PasswordConfirmation { get; init; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için aydınlatma metnini okuyun.")]
        public bool IsPrivacyNoticeRead { get; init; }

        [Display(Name = "Yurt")]
        [Required(ErrorMessage = "Yurdunuzu seçin.")]
        public Guid? DormitoryId { get; init; }

        [Display(Name = "Oda Numarası")]
        [Required(ErrorMessage = "Oda numaranızı girin.")]
        [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
        public string RoomNumber { get; init; } = string.Empty;

        [Display(Name = "T.C. Kimlik Numarası")]
        [Required(ErrorMessage = "T.C. kimlik numaranızı girin.")]
        [RegularExpression("[1-9][0-9]{10}", ErrorMessage = "Geçerli bir T.C. kimlik numarası girin.")]
        public string NationalId { get; init; } = string.Empty;
    }
}
