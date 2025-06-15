using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class LayoutItemMapper
    {
        internal static async Task<List<LayoutItem>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<LayoutItem>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static LayoutItem Map(SqlDataReader reader)
        {
            return new LayoutItem
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                Type = Enum.Parse<LayoutItemType>(reader.GetString(reader.GetOrdinal("type"))),
                ColumnIndex = reader.IsDBNull(reader.GetOrdinal("column_index")) ? null : reader.GetByte(reader.GetOrdinal("column_index")),
                RowIndex = reader.IsDBNull(reader.GetOrdinal("row_index")) ? null : reader.GetByte(reader.GetOrdinal("row_index")),
                Wall = reader.IsDBNull(reader.GetOrdinal("wall")) ? null : Enum.Parse<LayoutWall>(reader.GetString(reader.GetOrdinal("wall"))),
                WallIndex = reader.IsDBNull(reader.GetOrdinal("wall_index")) ? null : reader.GetByte(reader.GetOrdinal("wall_index")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
