using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateLaundryRoomRequestDto : CreateLaundryRoomRequestDto
    {
        [Display(Name = "Randevuya Açık")]
        public bool IsActive { get; init; }
    }
}
