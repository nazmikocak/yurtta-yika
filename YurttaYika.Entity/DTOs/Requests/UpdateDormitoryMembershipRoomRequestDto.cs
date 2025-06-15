using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record UpdateDormitoryMembershipRoomRequestDto
    {
        [Display(Name = "Oda Numarası")]
        [Required(ErrorMessage = "Oda numarasını girin.")]
        [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
        public string RoomNumber { get; init; } = string.Empty;
    }
}
