using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateContactMessageRequestDto
    {
        [Required(ErrorMessage = "Mesajın durumunu seçin.")]
        public bool? IsRead { get; init; }
    }
}
