using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class StudentRepository : IStudentRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public StudentRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<(List<Student> Items, int TotalCount)?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, DateOnly monthStartsOn, DateTime now, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_students_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_floor", SqlDbType.NVarChar, 8).Value = (object?)floor ?? DBNull.Value;
            command.Parameters.Add("@p_created_from", SqlDbType.DateTime2).Value = (object?)createdFrom ?? DBNull.Value;
            command.Parameters.Add("@p_month_starts_on", SqlDbType.Date).Value = monthStartsOn;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await StudentMapper.MapPageAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Student?> GetByIdAsync(Guid id, Guid dormitoryId, DateTime now, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_student_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await StudentMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<StudentStatsResponseDto> GetStatsByDormitoryIdAsync(Guid dormitoryId, DateTime now, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_student_stats_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await using var reader = await command.ExecuteReaderAsync(ct);
            await reader.ReadAsync(ct);
            return new StudentStatsResponseDto
            {
                TotalCount = reader.GetInt32(reader.GetOrdinal("total_count")),
                ApprovedCount = reader.GetInt32(reader.GetOrdinal("approved_count")),
                PendingCount = reader.GetInt32(reader.GetOrdinal("pending_count")),
                BlockedCount = reader.GetInt32(reader.GetOrdinal("blocked_count"))
            };
        }


        /// <inheritdoc />
        public async Task<DateTime?> GetBlockAsync(Guid userId, DateTime now, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_student_block", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            return await command.ExecuteScalarAsync(ct) is DateTime blockedUntil ? DateTime.SpecifyKind(blockedUntil, DateTimeKind.Utc) : null;
        }
    }
}
