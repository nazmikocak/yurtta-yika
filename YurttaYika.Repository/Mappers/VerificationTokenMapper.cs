using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class VerificationTokenMapper
    {
        internal static async Task<VerificationToken?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        private static VerificationToken Map(SqlDataReader reader)
        {
            return new VerificationToken
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
                Purpose = Enum.Parse<VerificationPurpose>(reader.GetString(reader.GetOrdinal("purpose"))),
                TokenHash = reader.GetString(reader.GetOrdinal("token_hash")),
                ExpiresAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("expires_at")), DateTimeKind.Utc),
                UsedAt = reader.IsDBNull(reader.GetOrdinal("used_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("used_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
