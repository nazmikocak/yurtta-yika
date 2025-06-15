using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public record CreateLaundryRoomRequestDto
    {
        [Display(Name = "Çamaşırhane Adı")]
        [Required(ErrorMessage = "Çamaşırhane adını girin.")]
        [StringLength(100, ErrorMessage = "Çamaşırhane adı en fazla 100 karakter olabilir.")]
        public string Name { get; init; } = string.Empty;

        [Display(Name = "Genişlik (Kare)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(2, 12, ErrorMessage = "2 ile 12 arasında bir sayı girin.")]
        public int? ColumnCount { get; init; }

        [Display(Name = "Derinlik (Kare)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(2, 12, ErrorMessage = "2 ile 12 arasında bir sayı girin.")]
        public int? RowCount { get; init; }
    }
}
