using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class ContactMessageMapper
    {
        internal static async Task<ContactMessage?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<List<ContactMessage>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<ContactMessage>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static ContactMessage Map(SqlDataReader reader)
        {
            return new ContactMessage
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                Topic = Enum.Parse<ContactTopic>(reader.GetString(reader.GetOrdinal("topic"))),
                FullName = reader.GetString(reader.GetOrdinal("full_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                DormitoryName = reader.IsDBNull(reader.GetOrdinal("dormitory_name")) ? null : reader.GetString(reader.GetOrdinal("dormitory_name")),
                Location = reader.IsDBNull(reader.GetOrdinal("location")) ? null : reader.GetString(reader.GetOrdinal("location")),
                Message = reader.GetString(reader.GetOrdinal("message")),
                ReadAt = reader.IsDBNull(reader.GetOrdinal("read_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("read_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
