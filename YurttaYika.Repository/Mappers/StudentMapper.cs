using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class StudentMapper
    {
        /// <summary>
        /// Reads one student together with the reviewer and the appointment totals.
        /// </summary>
        internal static async Task<Student?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
        {
            if (!await reader.ReadAsync(ct))
            {
                return null;
            }

            var student = Map(reader);
            student.ReviewerFirstName = reader.IsDBNull(reader.GetOrdinal("reviewer_first_name")) ? null : reader.GetString(reader.GetOrdinal("reviewer_first_name"));
            student.ReviewerLastName = reader.IsDBNull(reader.GetOrdinal("reviewer_last_name")) ? null : reader.GetString(reader.GetOrdinal("reviewer_last_name"));
            student.TotalAppointmentCount = reader.GetInt32(reader.GetOrdinal("total_count"));
            student.CompletedAppointmentCount = reader.GetInt32(reader.GetOrdinal("completed_count"));
            student.NoShowCount = reader.GetInt32(reader.GetOrdinal("no_show_count"));
            return student;
        }


        internal static async Task<(List<Student> Items, int TotalCount)?> MapPageAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Student>();
            var totalCount = 0;
            while (await reader.ReadAsync(ct))
            {
                var student = Map(reader);
                student.MonthlyAppointmentCount = reader.GetInt32(reader.GetOrdinal("monthly_appointment_count"));
                items.Add(student);
                totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
            }

            return items.Count > 0 ? (items, totalCount) : null;
        }


        private static Student Map(SqlDataReader reader)
        {
            return new Student
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                FirstName = reader.GetString(reader.GetOrdinal("first_name")),
                LastName = reader.GetString(reader.GetOrdinal("last_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                IsEmailVerified = reader.GetBoolean(reader.GetOrdinal("is_email_verified")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                NationalIdLastTwo = reader.IsDBNull(reader.GetOrdinal("national_id_last_two")) ? null : reader.GetString(reader.GetOrdinal("national_id_last_two")),
                Status = Enum.Parse<MembershipStatus>(reader.GetString(reader.GetOrdinal("membership_status"))),
                RoomNumber = reader.IsDBNull(reader.GetOrdinal("room_number")) ? null : reader.GetString(reader.GetOrdinal("room_number")),
                RequestedRoomNumber = reader.IsDBNull(reader.GetOrdinal("requested_room_number")) ? null : reader.GetString(reader.GetOrdinal("requested_room_number")),
                BlockedUntil = reader.IsDBNull(reader.GetOrdinal("blocked_until")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("blocked_until")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc)
            };
        }
    }
}
