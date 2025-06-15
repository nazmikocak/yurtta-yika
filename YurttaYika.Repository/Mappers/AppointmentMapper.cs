using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class AppointmentMapper
    {
        internal static async Task<Appointment?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<Appointment?> MapSingleWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapDetails(reader) : null;


        internal static async Task<(List<Appointment> Items, int TotalCount)?> MapPageAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Appointment>();
            var totalCount = 0;
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapDetails(reader));
                totalCount = reader.GetInt32(reader.GetOrdinal("total_count"));
            }

            return items.Count > 0 ? (items, totalCount) : null;
        }


        internal static async Task<List<Appointment>?> MapListBusyAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Appointment>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(new Appointment
                {
                    MachineId = reader.GetGuid(reader.GetOrdinal("machine_id")),
                    StartsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("starts_at")), DateTimeKind.Utc),
                    EndsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("ends_at")), DateTimeKind.Utc)
                });
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<List<Appointment>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Appointment>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<List<Appointment>?> MapListWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Appointment>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapDetails(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static Appointment MapDetails(SqlDataReader reader)
        {
            var appointment = Map(reader);
            appointment.MachineCode = reader.GetString(reader.GetOrdinal("machine_code"));
            appointment.MachineType = Enum.Parse<MachineType>(reader.GetString(reader.GetOrdinal("machine_type")));
            appointment.MachineStackLevel = reader.GetByte(reader.GetOrdinal("machine_stack_level"));
            appointment.LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id"));
            appointment.LaundryRoomName = reader.GetString(reader.GetOrdinal("laundry_room_name"));
            appointment.DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id"));
            appointment.DormitoryName = reader.GetString(reader.GetOrdinal("dormitory_name"));
            appointment.FirstName = reader.GetString(reader.GetOrdinal("first_name"));
            appointment.LastName = reader.GetString(reader.GetOrdinal("last_name"));
            appointment.Email = reader.GetString(reader.GetOrdinal("email"));
            appointment.RoomNumber = reader.IsDBNull(reader.GetOrdinal("room_number")) ? null : reader.GetString(reader.GetOrdinal("room_number"));
            return appointment;
        }


        private static Appointment Map(SqlDataReader reader)
        {
            return new Appointment
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
                MachineId = reader.GetGuid(reader.GetOrdinal("machine_id")),
                LocalDate = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("local_date")),
                StartsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("starts_at")), DateTimeKind.Utc),
                EndsAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("ends_at")), DateTimeKind.Utc),
                CancelUntil = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("cancel_until")), DateTimeKind.Utc),
                CheckInOpensAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("check_in_opens_at")), DateTimeKind.Utc),
                CheckInClosesAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("check_in_closes_at")), DateTimeKind.Utc),
                Status = Enum.Parse<AppointmentStatus>(reader.GetString(reader.GetOrdinal("status"))),
                TicketKey = reader.GetString(reader.GetOrdinal("ticket_key")),
                TicketCode = reader.GetString(reader.GetOrdinal("ticket_code")),
                CheckedInAt = reader.IsDBNull(reader.GetOrdinal("checked_in_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("checked_in_at")), DateTimeKind.Utc),
                CheckedInById = reader.IsDBNull(reader.GetOrdinal("checked_in_by_id")) ? null : reader.GetGuid(reader.GetOrdinal("checked_in_by_id")),
                CancelledAt = reader.IsDBNull(reader.GetOrdinal("cancelled_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("cancelled_at")), DateTimeKind.Utc),
                CancelledById = reader.IsDBNull(reader.GetOrdinal("cancelled_by_id")) ? null : reader.GetGuid(reader.GetOrdinal("cancelled_by_id")),
                CancellationReason = reader.IsDBNull(reader.GetOrdinal("cancellation_reason")) ? null : Enum.Parse<CancellationReason>(reader.GetString(reader.GetOrdinal("cancellation_reason"))),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
