using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateLaundryRoomClosureRequestDto
    {
        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Tarihi seçin.")]
        public DateOnly? ClosedOn { get; init; }

        [Display(Name = "Neden")]
        [Required(ErrorMessage = "Kapalı olma nedenini yazın.")]
        [StringLength(200, ErrorMessage = "Neden en fazla 200 karakter olabilir.")]
        public string Reason { get; init; } = string.Empty;
    }
}
