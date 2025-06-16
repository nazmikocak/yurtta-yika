using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CheckTicketRequestDto
    {
        [Display(Name = "Bilet Kodu")]
        [Required(ErrorMessage = "Bilet kodunu girin.")]
        [StringLength(64, ErrorMessage = "Bilet kodu geçersiz.")]
        public string Ticket { get; init; } = string.Empty;
    }
}
