using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete;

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
        return await DormitoryMembershipMapper.ToDormitoryMembershipAsync(reader, ct)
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
}
