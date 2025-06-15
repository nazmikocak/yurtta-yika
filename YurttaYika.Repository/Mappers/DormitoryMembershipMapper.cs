using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class DormitoryMembershipMapper
    {
        internal static async Task<DormitoryMembership?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        private static DormitoryMembership Map(SqlDataReader reader)
        {
            return new DormitoryMembership
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
                DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                Status = Enum.Parse<MembershipStatus>(reader.GetString(reader.GetOrdinal("status"))),
                RoomNumber = reader.IsDBNull(reader.GetOrdinal("room_number")) ? null : reader.GetString(reader.GetOrdinal("room_number")),
                RequestedRoomNumber = reader.IsDBNull(reader.GetOrdinal("requested_room_number")) ? null : reader.GetString(reader.GetOrdinal("requested_room_number")),
                RejectionReason = reader.IsDBNull(reader.GetOrdinal("rejection_reason")) ? null : reader.GetString(reader.GetOrdinal("rejection_reason")),
                CardNumber = reader.IsDBNull(reader.GetOrdinal("card_number")) ? null : reader.GetInt32(reader.GetOrdinal("card_number")),
                CardKey = reader.IsDBNull(reader.GetOrdinal("card_key")) ? null : reader.GetString(reader.GetOrdinal("card_key")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
