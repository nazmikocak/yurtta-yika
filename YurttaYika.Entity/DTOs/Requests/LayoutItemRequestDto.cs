using System.ComponentModel.DataAnnotations;
using YurttaYika.Entity.Enums;

namespace YurttaYika.Entity.DTOs.Requests
{
    public sealed record LayoutItemRequestDto
    {
        [Required(ErrorMessage = "Ögenin türü eksik.")]
        public LayoutItemType? Type { get; init; }

        [Range(0, 19, ErrorMessage = "Ögenin yeri geçersiz.")]
        public int? ColumnIndex { get; init; }

        [Range(0, 19, ErrorMessage = "Ögenin yeri geçersiz.")]
        public int? RowIndex { get; init; }

        public LayoutWall? Wall { get; init; }

        [Range(0, 19, ErrorMessage = "Ögenin yeri geçersiz.")]
        public int? WallIndex { get; init; }
    }
}
