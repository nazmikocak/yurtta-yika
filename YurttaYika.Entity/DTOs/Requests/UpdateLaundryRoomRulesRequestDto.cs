using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public record UpdateLaundryRoomRulesRequestDto
    {
        [Display(Name = "Hafta İçi")]
        public bool IsWeekdayOpen { get; init; }

        [Display(Name = "Açılış")]
        [DataType(DataType.Time)]
        public TimeOnly? WeekdayOpensAt { get; init; }

        [Display(Name = "Kapanış")]
        [DataType(DataType.Time)]
        public TimeOnly? WeekdayClosesAt { get; init; }

        [Display(Name = "Cumartesi")]
        public bool IsSaturdayOpen { get; init; }

        [Display(Name = "Açılış")]
        [DataType(DataType.Time)]
        public TimeOnly? SaturdayOpensAt { get; init; }

        [Display(Name = "Kapanış")]
        [DataType(DataType.Time)]
        public TimeOnly? SaturdayClosesAt { get; init; }

        [Display(Name = "Pazar")]
        public bool IsSundayOpen { get; init; }

        [Display(Name = "Açılış")]
        [DataType(DataType.Time)]
        public TimeOnly? SundayOpensAt { get; init; }

        [Display(Name = "Kapanış")]
        [DataType(DataType.Time)]
        public TimeOnly? SundayClosesAt { get; init; }

        [Display(Name = "Yıkama Süresi (dk)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(15, 240, ErrorMessage = "15 ile 240 arasında bir sayı girin.")]
        public int? WashDurationMinutes { get; init; }

        [Display(Name = "Kurutma Süresi (dk)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(15, 240, ErrorMessage = "15 ile 240 arasında bir sayı girin.")]
        public int? DryDurationMinutes { get; init; }

        [Display(Name = "En İleri Tarih (Gün)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(1, 60, ErrorMessage = "1 ile 60 arasında bir sayı girin.")]
        public int? MaxDaysAhead { get; init; }

        [Display(Name = "Günlük Hak (Tür Başına)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(1, 10, ErrorMessage = "1 ile 10 arasında bir sayı girin.")]
        public int? DailyLimit { get; init; }

        [Display(Name = "İptal Sınırı (dk Önce)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(0, 1440, ErrorMessage = "0 ile 1440 arasında bir sayı girin.")]
        public int? CancelLimitMinutes { get; init; }

        [Display(Name = "Erken Giriş (dk)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(0, 60, ErrorMessage = "0 ile 60 arasında bir sayı girin.")]
        public int? CheckInBeforeMinutes { get; init; }

        [Display(Name = "Geç Giriş (dk)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(1, 240, ErrorMessage = "1 ile 240 arasında bir sayı girin.")]
        public int? CheckInAfterMinutes { get; init; }

        [Display(Name = "Gelinmeme Sınırı")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(1, 30, ErrorMessage = "1 ile 30 arasında bir sayı girin.")]
        public int? NoShowLimit { get; init; }

        [Display(Name = "Engel Süresi (Gün)")]
        [Required(ErrorMessage = "Bu alanı doldurun.")]
        [Range(1, 90, ErrorMessage = "1 ile 90 arasında bir sayı girin.")]
        public int? BlockDays { get; init; }
    }
}
