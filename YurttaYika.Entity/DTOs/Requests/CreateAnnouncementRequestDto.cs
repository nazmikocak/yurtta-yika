using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateAnnouncementRequestDto
    {
        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Duyurunun başlığını girin.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; init; } = string.Empty;

        [Display(Name = "Metin")]
        [Required(ErrorMessage = "Duyurunun metnini girin.")]
        [StringLength(2000, ErrorMessage = "Metin en fazla 2000 karakter olabilir.")]
        public string Body { get; init; } = string.Empty;

        [Display(Name = "Başlangıç")]
        [Required(ErrorMessage = "Başlangıç zamanını seçin.")]
        public DateTime? StartsAt { get; init; }

        [Display(Name = "Bitiş")]
        [Required(ErrorMessage = "Bitiş zamanını seçin.")]
        public DateTime? EndsAt { get; init; }

        public bool SendsEmail { get; init; }
    }
}
