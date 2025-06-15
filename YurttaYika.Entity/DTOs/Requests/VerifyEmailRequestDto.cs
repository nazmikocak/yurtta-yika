using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record VerifyEmailRequestDto
    {
        [Required(ErrorMessage = "Bağlantı geçersiz. Lütfen e-postanızdaki bağlantıyı yeniden açın.")]
        [StringLength(100, ErrorMessage = "Bağlantı geçersiz. Lütfen e-postanızdaki bağlantıyı yeniden açın.")]
        public string Token { get; init; } = string.Empty;
    }
}
