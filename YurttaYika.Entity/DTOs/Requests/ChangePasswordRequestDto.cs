using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public record ChangePasswordRequestDto
    {
        [Display(Name = "Mevcut Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Mevcut şifrenizi girin.")]
        public string CurrentPassword { get; init; } = string.Empty;

        [Display(Name = "Yeni Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Yeni şifrenizi girin.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string NewPassword { get; init; } = string.Empty;

        [Display(Name = "Yeni Şifre Tekrarı")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifrenizi yeniden girin.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifreler eşleşmiyor.")]
        public string NewPasswordConfirmation { get; init; } = string.Empty;
    }
}
