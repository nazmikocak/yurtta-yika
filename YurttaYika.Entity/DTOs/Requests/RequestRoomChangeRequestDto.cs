using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record RequestRoomChangeRequestDto
    {
        [Display(Name = "Yeni Oda Numarası")]
        [Required(ErrorMessage = "Yeni oda numaranızı girin.")]
        [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
        public string RoomNumber { get; init; } = string.Empty;
    }
}
