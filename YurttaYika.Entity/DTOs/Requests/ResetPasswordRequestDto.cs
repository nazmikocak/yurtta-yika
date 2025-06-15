using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record ResetPasswordRequestDto
    {
        [Required(ErrorMessage = "Bağlantı geçersiz. Lütfen e-postanızdaki bağlantıyı yeniden açın.")]
        [StringLength(100, ErrorMessage = "Bağlantı geçersiz. Lütfen e-postanızdaki bağlantıyı yeniden açın.")]
        public string Token { get; init; } = string.Empty;

        [Display(Name = "Yeni Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Yeni şifrenizi girin.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string Password { get; init; } = string.Empty;

        [Display(Name = "Yeni Şifre Tekrarı")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifrenizi yeniden girin.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        public string PasswordConfirmation { get; init; } = string.Empty;
    }
}
