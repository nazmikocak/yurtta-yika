using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.DTOs.Requests
{
    public abstract record PaginationRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Sayfa numarası 1 veya daha büyük olmalıdır.")]
        public int Page { get; init; } = 1;

        [Range(1, 200, ErrorMessage = "Sayfa boyutu 1 ile 200 arasında olmalıdır.")]
        public int PageSize { get; init; } = 10;

        [StringLength(100, ErrorMessage = "Arama metni en fazla 100 karakter olabilir.")]
        public string? Search { get; init; }

        [StringLength(30, ErrorMessage = "Sıralama alanı geçersiz.")]
        public string? Sort { get; init; }

        [RegularExpression("asc|desc", ErrorMessage = "Sıralama yönü geçersiz.")]
        public string? Direction { get; init; }
    }
}
