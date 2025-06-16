using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class AnnouncementMapper
    {
        internal static async Task<Announcement?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<List<Announcement>?> MapListWithCountsAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Announcement>();
            while (await reader.ReadAsync(ct))
            {
                var announcement = Map(reader);
                announcement.ReadCount = reader.GetInt32(reader.GetOrdinal("read_count"));
                announcement.AudienceCount = reader.GetInt32(reader.GetOrdinal("audience_count"));
                items.Add(announcement);
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<List<Announcement>?> MapListWithReadAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Announcement>();
            while (await reader.ReadAsync(ct))
            {
                var announcement = Map(reader);
                announcement.IsRead = reader.GetBoolean(reader.GetOrdinal("is_read"));
                announcement.Dormitory = announcement.DormitoryId is null ? null : new Dormitory
                {
                    Id = announcement.DormitoryId.Value,
                    Name = reader.GetString(reader.GetOrdinal("dormitory_name"))
                };
                items.Add(announcement);
            }

            return items.Count > 0 ? items : null;
        }


        private static Announcement Map(SqlDataReader reader)
        {
            return new Announcement
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                DormitoryId = reader.IsDBNull(reader.GetOrdinal("dormitory_id")) ? null : reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                AuthorId = reader.GetGuid(reader.GetOrdinal("author_id")),
                Title = reader.GetString(reader.GetOrdinal("title")),
                Body = reader.GetString(reader.GetOrdinal("body")),
                StartsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("starts_at")), DateTimeKind.Utc),
                EndsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("ends_at")), DateTimeKind.Utc),
                SendsEmail = reader.GetBoolean(reader.GetOrdinal("sends_email")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
