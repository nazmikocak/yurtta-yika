using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateAttendantRequestDto
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adı girin.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;
    }
}
