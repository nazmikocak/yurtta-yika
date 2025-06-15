using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class DistrictMapper
    {
        internal static async Task<District?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<List<District>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<District>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static District Map(SqlDataReader reader)
        {
            return new District
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                CityId = reader.GetGuid(reader.GetOrdinal("city_id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
