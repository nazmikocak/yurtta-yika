using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateDormitoryRequestDto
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

        [Display(Name = "Ad")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string? ManagerFirstName { get; init; }

        [Display(Name = "Soyad")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string? ManagerLastName { get; init; }

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
        public string? ManagerEmail { get; init; }
    }
}
