using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record RejectDormitoryMembershipRequestDto
    {
        [Display(Name = "Ret Nedeni")]
        [Required(ErrorMessage = "Ret nedenini girin.")]
        [StringLength(500, ErrorMessage = "Ret nedeni en fazla 500 karakter olabilir.")]
        public string Reason { get; init; } = string.Empty;
    }
}
