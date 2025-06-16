using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class UserMapper
    {
        internal static async Task<User?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        /// <summary>
        /// Reads a user together with the latest membership and the dormitory of it.
        /// </summary>
        internal static async Task<User?> MapWithMembershipAsync(SqlDataReader reader, CancellationToken ct)
        {
            if (!await reader.ReadAsync(ct))
            {
                return null;
            }

            var user = Map(reader);
            user.HasJoined = reader.GetBoolean(reader.GetOrdinal("has_joined"));
            user.Membership = MapMembership(reader, user.Id);
            return user;
        }


        /// <summary>
        /// Reads the accounts of the user list; the passwords and national ids are not in it.
        /// </summary>
        internal static async Task<List<User>?> MapListWithDormitoryAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<User>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapListed(reader));
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<List<User>?> MapRecipientListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<User>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(new User
                {
                    Id = reader.GetGuid(reader.GetOrdinal("id")),
                    Role = Enum.Parse<UserRole>(reader.GetString(reader.GetOrdinal("role"))),
                    FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                    LastName = reader.GetString(reader.GetOrdinal("last_name")),
                    Email = reader.GetString(reader.GetOrdinal("email"))
                });
            }

            return items.Count > 0 ? items : null;
        }


        private static User MapListed(SqlDataReader reader)
        {
            var user = new User
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                Role = Enum.Parse<UserRole>(reader.GetString(reader.GetOrdinal("role"))),
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("is_email_verified")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                HasJoined = reader.GetBoolean(reader.GetOrdinal("has_joined")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("last_login_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc)
            };

            if (!reader.IsDBNull(reader.GetOrdinal("dormitory_id")))
            {
                var dormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id"));
                user.Membership = new DormitoryMembership
                {
                    UserId = user.Id,
                    DormitoryId = dormitoryId,
                    Dormitory = new Dormitory { Id = dormitoryId, Name = reader.GetString(reader.GetOrdinal("dormitory_name")) }
                };
            }

            return user;
        }


        private static User Map(SqlDataReader reader)
        {
            return new User
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                Role = Enum.Parse<UserRole>(reader.GetString(reader.GetOrdinal("role"))),
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                PasswordHash = reader.IsDBNull(reader.GetOrdinal("password_hash")) ? null : reader.GetString(reader.GetOrdinal("password_hash")),
                NationalIdHash = reader.IsDBNull(reader.GetOrdinal("national_id_hash")) ? null : reader.GetString(reader.GetOrdinal("national_id_hash")),
                NationalIdLastTwo = reader.IsDBNull(reader.GetOrdinal("national_id_last_two")) ? null : reader.GetString(reader.GetOrdinal("national_id_last_two")),
                IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("is_email_verified")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                ReceivesAnnouncementEmails = reader.GetBoolean(reader.GetOrdinal("receives_announcement_emails")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("last_login_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }


        private static DormitoryMembership? MapMembership(SqlDataReader reader, Guid userId)
        {
            if (reader.IsDBNull(reader.GetOrdinal("membership_id")))
            {
                return null;
            }

            var dormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id"));
            return new DormitoryMembership
            {
                Id = reader.GetGuid(reader.GetOrdinal("membership_id")),
                UserId = userId,
                DormitoryId = dormitoryId,
                Status = Enum.Parse<MembershipStatus>(reader.GetString(reader.GetOrdinal("membership_status"))),
                RoomNumber = reader.IsDBNull(reader.GetOrdinal("room_number")) ? null : reader.GetString(reader.GetOrdinal("room_number")),
                RequestedRoomNumber = reader.IsDBNull(reader.GetOrdinal("requested_room_number")) ? null : reader.GetString(reader.GetOrdinal("requested_room_number")),
                RejectionReason = reader.IsDBNull(reader.GetOrdinal("rejection_reason")) ? null : reader.GetString(reader.GetOrdinal("rejection_reason")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("membership_created_at")), DateTimeKind.Utc),
                Dormitory = reader.IsDBNull(reader.GetOrdinal("dormitory_name")) ? null : new Dormitory
                {
                    Id = dormitoryId,
                    Name = reader.GetString(reader.GetOrdinal("dormitory_name")),
                    Status = Enum.Parse<DormitoryStatus>(reader.GetString(reader.GetOrdinal("dormitory_status")))
                }
            };
        }
    }
}
