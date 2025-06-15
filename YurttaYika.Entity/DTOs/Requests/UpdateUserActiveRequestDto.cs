using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateUserActiveRequestDto
    {
        [Required(ErrorMessage = "Hesabın durumunu seçin.")]
        public bool? IsActive { get; init; }
    }
}
