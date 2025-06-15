using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Reads the students and applications of a dormitory.
    /// </summary>
    public interface IStudentRepository
    {
        /// <summary>
        /// Returns a filtered page of students and applications.
        /// </summary>
        Task<(List<Student> Items, int TotalCount)?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, DateOnly monthStartsOn, DateTime now, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default);

        /// <summary>
        /// Returns a student of the dormitory with the appointment totals.
        /// </summary>
        Task<Student?> GetByIdAsync(Guid id, Guid dormitoryId, DateTime now, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of students by status.
        /// </summary>
        Task<StudentStatsResponseDto> GetStatsByDormitoryIdAsync(Guid dormitoryId, DateTime now, CancellationToken ct = default);


        /// <summary>
        /// Returns until when a student cannot book, or null when there is no block.
        /// </summary>
        Task<DateTime?> GetBlockAsync(Guid userId, DateTime now, CancellationToken ct = default);
    }
}
