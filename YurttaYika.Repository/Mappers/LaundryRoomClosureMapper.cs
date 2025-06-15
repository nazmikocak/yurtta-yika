using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class LaundryRoomClosureMapper
    {
        internal static async Task<LaundryRoomClosure?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<List<LaundryRoomClosure>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<LaundryRoomClosure>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static LaundryRoomClosure Map(SqlDataReader reader)
        {
            return new LaundryRoomClosure
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                ClosedOn = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("closed_on")),
                Reason = reader.GetString(reader.GetOrdinal("reason")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
