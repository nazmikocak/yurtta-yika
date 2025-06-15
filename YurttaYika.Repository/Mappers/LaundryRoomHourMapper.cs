using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class LaundryRoomHourMapper
    {
        internal static async Task<List<LaundryRoomHour>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<LaundryRoomHour>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static LaundryRoomHour Map(SqlDataReader reader)
        {
            return new LaundryRoomHour
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                DayOfWeek = (DayOfWeek)reader.GetByte(reader.GetOrdinal("day_of_week")),
                OpensAt = reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("opens_at")),
                ClosesAt = reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("closes_at")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
