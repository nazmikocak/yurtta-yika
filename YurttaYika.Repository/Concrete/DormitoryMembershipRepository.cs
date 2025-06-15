using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class DormitoryMembershipRepository : IDormitoryMembershipRepository
    {
        /// <inheritdoc />
        public async Task<DormitoryMembership> CreateAsync(DormitoryMembership membership, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = membership.UserId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = membership.DormitoryId;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = membership.Status.ToString();
            command.Parameters.Add("@p_room_number", SqlDbType.NVarChar, 10).Value = (object?)membership.RoomNumber ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_dormitory_membership returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid userId, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await command.ExecuteNonQueryAsync(ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership> CreateAttendantAsync(Guid userId, Guid dormitoryId, string cardKey, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_attendant_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_card_key", SqlDbType.NVarChar, 64).Value = cardKey;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_attendant_membership returned no row.");
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> ApproveAsync(Guid userId, Guid dormitoryId, Guid reviewedById, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_approve_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_reviewed_by_id", SqlDbType.UniqueIdentifier).Value = reviewedById;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> RejectAsync(Guid userId, Guid dormitoryId, string reason, Guid reviewedById, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_reject_dormitory_membership", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_rejection_reason", SqlDbType.NVarChar, 500).Value = reason;
            command.Parameters.Add("@p_reviewed_by_id", SqlDbType.UniqueIdentifier).Value = reviewedById;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> RequestRoomAsync(Guid userId, string roomNumber, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_request_dormitory_membership_room", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_requested_room_number", SqlDbType.NVarChar, 10).Value = roomNumber;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryMembership?> UpdateRoomAsync(Guid userId, Guid dormitoryId, string roomNumber, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_dormitory_membership_room", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_room_number", SqlDbType.NVarChar, 10).Value = roomNumber;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMembershipMapper.MapSingleAsync(reader, ct);
        }
    }
}
