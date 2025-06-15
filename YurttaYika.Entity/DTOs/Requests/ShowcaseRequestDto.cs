using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record ShowcaseRequestDto
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(60, MinimumLength = 5, ErrorMessage = "Ad soyad 5 ile 60 karakter arasında olmalıdır.")]
        public string FullName { get; init; } = string.Empty;

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Telefon")]
        [DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        public string? PhoneNumber { get; init; }

        [Display(Name = "Oda No")]
        [Range(1, 999, ErrorMessage = "Oda numarası 1 ile 999 arasında olmalıdır.")]
        public int? RoomNumber { get; init; }

        [Display(Name = "Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string Password { get; init; } = string.Empty;

        [Display(Name = "Şifre Tekrar")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        public string PasswordAgain { get; init; } = string.Empty;

        [Display(Name = "Yurt")]
        [Required(ErrorMessage = "Yurdunuzu seçin.")]
        public int? DormitoryId { get; init; }

        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Başlangıç tarihini seçin.")]
        public DateTime? StartDate { get; init; }

        [Display(Name = "Açıklama")]
        [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
        public string? Description { get; init; }

        [Required(ErrorMessage = "Makine türünü seçin.")]
        public string? MachineType { get; init; }

        [Display(Name = "E-posta ile de gönder")]
        public bool SendMail { get; init; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için metni onaylayın.")]
        public bool IsAccepted { get; init; }
    }
}
