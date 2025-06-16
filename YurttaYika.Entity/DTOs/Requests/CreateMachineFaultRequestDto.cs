using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record CreateMachineFaultRequestDto
    {
        [Display(Name = "Makine")]
        [Required(ErrorMessage = "Makineyi seçin.")]
        public Guid? MachineId { get; init; }

        [Display(Name = "Sorun")]
        [Required(ErrorMessage = "Sorunu seçin.")]
        public MachineProblem? Problem { get; init; }

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; init; }
    }
}
