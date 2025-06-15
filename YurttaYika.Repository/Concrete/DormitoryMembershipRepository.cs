using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class DormitoryMembershipRepository : IDormitoryMembershipRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public DormitoryMembershipRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<DormitoryMembership>?> GetAllStudentsAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, DateOnly monthStartsOn, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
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
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapStudentListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetStudentCountAsync(Guid dormitoryId, string? search, StudentStatus? status, string? floor, DateTime? createdFrom, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_student_count_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_floor", SqlDbType.NVarChar, 8).Value = (object?)floor ?? DBNull.Value;
            command.Parameters.Add("@p_created_from", SqlDbType.DateTime2).Value = (object?)createdFrom ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> GetStudentAsync(Guid userId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_student_by_user_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapStudentAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<DormitoryMembership>?> GetAllAttendantsAsync(Guid dormitoryId, string? search, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_attendants_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapAttendantListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetAttendantCountAsync(Guid dormitoryId, string? search, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_attendant_count_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> GetAttendantAsync(Guid userId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_attendant_by_user_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapAttendantAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> GetAttendantByCardKeyAsync(string cardKey, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_attendant_by_card_key", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_card_key", SqlDbType.NVarChar, 64).Value = cardKey;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapAttendantAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership> CreateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = membership.Id;
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = membership.UserId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = membership.DormitoryId;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = membership.Status.ToString();
            command.Parameters.Add("@p_room_number", SqlDbType.NVarChar, 10).Value = (object?)membership.RoomNumber ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_dormitory_membership returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await command.ExecuteNonQueryAsync(ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership> CreateAttendantAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_attendant_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = membership.Id;
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = membership.UserId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = membership.DormitoryId;
            command.Parameters.Add("@p_card_key", SqlDbType.NVarChar, 64).Value = membership.CardKey;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_attendant_membership returned no row.");
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> UpdateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = membership.Id;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = membership.Status.ToString();
            command.Parameters.Add("@p_room_number", SqlDbType.NVarChar, 10).Value = (object?)membership.RoomNumber ?? DBNull.Value;
            command.Parameters.Add("@p_requested_room_number", SqlDbType.NVarChar, 10).Value = (object?)membership.RequestedRoomNumber ?? DBNull.Value;
            command.Parameters.Add("@p_rejection_reason", SqlDbType.NVarChar, 500).Value = (object?)membership.RejectionReason ?? DBNull.Value;
            command.Parameters.Add("@p_reviewed_by_id", SqlDbType.UniqueIdentifier).Value = (object?)membership.ReviewedById ?? DBNull.Value;
            command.Parameters.Add("@p_reviewed_at", SqlDbType.DateTime2).Value = (object?)membership.ReviewedAt ?? DBNull.Value;
            command.Parameters.Add("@p_updated_at", SqlDbType.DateTime2).Value = (object?)membership.UpdatedAt ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct);
        }
    }
}
