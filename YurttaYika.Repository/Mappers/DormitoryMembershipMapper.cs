using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class DormitoryMembershipMapper
    {
        internal static async Task<DormitoryMembership?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        /// <summary>
        /// Reads the membership of one student together with the reviewer and the appointment totals.
        /// </summary>
        internal static async Task<DormitoryMembership?> MapStudentAsync(SqlDataReader reader, CancellationToken ct)
        {
            if (!await reader.ReadAsync(ct))
            {
                return null;
            }

            var membership = MapStudent(reader);
            membership.TotalAppointmentCount = reader.GetInt32(reader.GetOrdinal("total_appointment_count"));
            membership.CompletedAppointmentCount = reader.GetInt32(reader.GetOrdinal("completed_appointment_count"));
            membership.NoShowCount = reader.GetInt32(reader.GetOrdinal("no_show_count"));
            membership.ReviewedBy = membership.ReviewedById is null ? null : new User
            {
                Id = membership.ReviewedById.Value,
                Role = UserRole.DormitoryManager,
                FirstName = reader.GetString(reader.GetOrdinal("reviewer_first_name")),
                LastName = reader.GetString(reader.GetOrdinal("reviewer_last_name")),
                Email = reader.GetString(reader.GetOrdinal("reviewer_email"))
            };
            return membership;
        }


        internal static async Task<List<DormitoryMembership>?> MapStudentListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<DormitoryMembership>();
            while (await reader.ReadAsync(ct))
            {
                var membership = MapStudent(reader);
                membership.MonthlyAppointmentCount = reader.GetInt32(reader.GetOrdinal("monthly_appointment_count"));
                items.Add(membership);
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<DormitoryMembership?> MapAttendantAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapAttendant(reader) : null;


        internal static async Task<List<DormitoryMembership>?> MapAttendantListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<DormitoryMembership>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapAttendant(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static DormitoryMembership MapStudent(SqlDataReader reader)
        {
            var membership = Map(reader);
            membership.BlockedUntil = reader.IsDBNull(reader.GetOrdinal("blocked_until")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("blocked_until")), DateTimeKind.Utc);
            membership.User = new User
            {
                Id = membership.UserId,
                Role = UserRole.Student,
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("is_email_verified")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                NationalIdLastTwo = reader.IsDBNull(reader.GetOrdinal("national_id_last_two")) ? null : reader.GetString(reader.GetOrdinal("national_id_last_two"))
            };
            return membership;
        }


        private static DormitoryMembership MapAttendant(SqlDataReader reader)
        {
            var membership = Map(reader);
            membership.User = new User
            {
                Id = membership.UserId,
                Role = UserRole.LaundryAttendant,
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                HasJoined = reader.GetBoolean(reader.GetOrdinal("has_joined")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("last_login_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("last_login_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("user_created_at")), DateTimeKind.Utc)
            };
            membership.Dormitory = new Dormitory
            {
                Id = membership.DormitoryId,
                Name = reader.GetString(reader.GetOrdinal("dormitory_name")),
                CardPrefix = reader.GetString(reader.GetOrdinal("card_prefix"))
            };
            return membership;
        }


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
                ReviewedById = reader.IsDBNull(reader.GetOrdinal("reviewed_by_id")) ? null : reader.GetGuid(reader.GetOrdinal("reviewed_by_id")),
                ReviewedAt = reader.IsDBNull(reader.GetOrdinal("reviewed_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("reviewed_at")), DateTimeKind.Utc),
                CardNumber = reader.IsDBNull(reader.GetOrdinal("card_number")) ? null : reader.GetInt32(reader.GetOrdinal("card_number")),
                CardKey = reader.IsDBNull(reader.GetOrdinal("card_key")) ? null : reader.GetString(reader.GetOrdinal("card_key")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
