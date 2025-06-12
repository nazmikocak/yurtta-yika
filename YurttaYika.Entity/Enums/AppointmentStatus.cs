using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.Enums
{
    public enum AppointmentStatus
    {
        [Display(Name = "Planlandı")]
        Scheduled,

        [Display(Name = "Tamamlandı")]
        Completed,

        [Display(Name = "İptal Edildi")]
        Cancelled
    }
}