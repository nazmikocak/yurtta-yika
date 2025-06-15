using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record AvailabilityFilterRequestDto
    {
        [Required(ErrorMessage = "Yapmak istediğiniz işlemi seçin.")]
        [EnumDataType(typeof(AppointmentOperation), ErrorMessage = "Geçerli bir işlem seçin.")]
        public AppointmentOperation? Operation { get; init; }

        [DataType(DataType.Date)]
        public DateOnly? Date { get; init; }
    }
}
