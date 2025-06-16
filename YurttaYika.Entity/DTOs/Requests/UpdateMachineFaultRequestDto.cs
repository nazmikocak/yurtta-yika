using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateMachineFaultRequestDto
    {
        [Required(ErrorMessage = "Arızanın durumunu seçin.")]
        public MachineFaultStatus? Status { get; init; }
    }
}
