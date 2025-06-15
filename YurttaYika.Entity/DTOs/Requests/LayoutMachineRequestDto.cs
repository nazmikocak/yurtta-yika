using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record LayoutMachineRequestDto
    {
        public Guid? Id { get; init; }

        [Display(Name = "Kod")]
        [Required(ErrorMessage = "Makine kodunu girin.")]
        [StringLength(10, ErrorMessage = "Makine kodu en fazla 10 karakter olabilir.")]
        public string Code { get; init; } = string.Empty;

        [Display(Name = "Tür")]
        [Required(ErrorMessage = "Makine türünü seçin.")]
        public MachineType? Type { get; init; }

        [Required(ErrorMessage = "Makinenin yeri eksik.")]
        [Range(0, 19, ErrorMessage = "Makinenin yeri geçersiz.")]
        public int? ColumnIndex { get; init; }

        [Required(ErrorMessage = "Makinenin yeri eksik.")]
        [Range(0, 19, ErrorMessage = "Makinenin yeri geçersiz.")]
        public int? RowIndex { get; init; }

        [Required(ErrorMessage = "Makinenin yeri eksik.")]
        [Range(0, 1, ErrorMessage = "Makinenin yeri geçersiz.")]
        public int? StackLevel { get; init; }
    }
}
