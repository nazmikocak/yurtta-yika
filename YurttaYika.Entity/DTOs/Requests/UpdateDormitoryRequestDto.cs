using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateDormitoryRequestDto
    {
        [Display(Name = "Yurt Adı")]
        [Required(ErrorMessage = "Yurt adını girin.")]
        [StringLength(150, ErrorMessage = "Yurt adı en fazla 150 karakter olabilir.")]
        public string Name { get; init; } = string.Empty;

        [Display(Name = "İlçe")]
        [Required(ErrorMessage = "İlçeyi seçin.")]
        public Guid? DistrictId { get; init; }

        [Display(Name = "Adres")]
        [Required(ErrorMessage = "Adresi girin.")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
        public string Address { get; init; } = string.Empty;

        [Display(Name = "Kart Kodu")]
        [Required(ErrorMessage = "Kart kodunu girin.")]
        [RegularExpression("[A-Z]{3}", ErrorMessage = "Kart kodu Türkçe karakter içermeyen üç büyük harf olmalıdır.")]
        public string CardPrefix { get; init; } = string.Empty;

        [Display(Name = "Durum")]
        [Required(ErrorMessage = "Durumu seçin.")]
        public DormitoryStatus? Status { get; init; }
    }
}
