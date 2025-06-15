using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class AttendantMapper
    {
        internal static async Task<Attendant?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<(List<Attendant> Items, int TotalCount)?> MapPageAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Attendant>();
            var totalCount = 0;
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
                totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
            }

            return items.Count > 0 ? (items, totalCount) : null;
        }


        private static Attendant Map(SqlDataReader reader)
        {
            return new Attendant
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                HasJoined = reader.GetBoolean(reader.GetOrdinal("has_joined")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("last_login_at")), DateTimeKind.Utc),
                CardPrefix = reader.GetString(reader.GetOrdinal("card_prefix")),
                CardNumber = reader.GetInt32(reader.GetOrdinal("card_number")),
                CardKey = reader.GetString(reader.GetOrdinal("card_key")),
                DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                DormitoryName = reader.GetString(reader.GetOrdinal("dormitory_name")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc)
            };
        }
    }
}
