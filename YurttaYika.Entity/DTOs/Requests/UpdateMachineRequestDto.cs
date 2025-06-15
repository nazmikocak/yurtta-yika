using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateMachineRequestDto
    {
        [Display(Name = "Kod")]
        [Required(ErrorMessage = "Makine kodunu girin.")]
        [StringLength(10, ErrorMessage = "Makine kodu en fazla 10 karakter olabilir.")]
        public string Code { get; init; } = string.Empty;

        [Display(Name = "Tür")]
        [Required(ErrorMessage = "Makine türünü seçin.")]
        public MachineType? Type { get; init; }

        [Display(Name = "Durum")]
        [Required(ErrorMessage = "Makine durumunu seçin.")]
        public MachineStatus? Status { get; init; }

        [Display(Name = "Marka ve Model")]
        [StringLength(100, ErrorMessage = "Marka ve model en fazla 100 karakter olabilir.")]
        public string? BrandModel { get; init; }

        [Display(Name = "Kapasite (kg)")]
        [Range(1, 50, ErrorMessage = "1 ile 50 arasında bir sayı girin.")]
        public int? CapacityKg { get; init; }

        [Display(Name = "Not")]
        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        public string? Note { get; init; }
    }
}
