using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class LaundryRoomMapper
    {
        internal static async Task<LaundryRoom?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<LaundryRoom?> MapWithCountsAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapCounts(reader) : null;


        internal static async Task<List<LaundryRoom>?> MapListWithHoursAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<LaundryRoom>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapHours(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static LaundryRoom MapHours(SqlDataReader reader)
        {
            var laundryRoom = MapCounts(reader);
            laundryRoom.TodayOpensAt = reader.IsDBNull(reader.GetOrdinal("today_opens_at")) ? null : reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("today_opens_at"));
            laundryRoom.TodayClosesAt = reader.IsDBNull(reader.GetOrdinal("today_closes_at")) ? null : reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("today_closes_at"));
            return laundryRoom;
        }


        private static LaundryRoom MapCounts(SqlDataReader reader)
        {
            var laundryRoom = Map(reader);
            laundryRoom.WashingMachineCount = reader.GetInt32(reader.GetOrdinal("washing_machine_count"));
            laundryRoom.DryingMachineCount = reader.GetInt32(reader.GetOrdinal("drying_machine_count"));
            return laundryRoom;
        }


        private static LaundryRoom Map(SqlDataReader reader)
        {
            return new LaundryRoom
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                ColumnCount = reader.GetByte(reader.GetOrdinal("column_count")),
                RowCount = reader.GetByte(reader.GetOrdinal("row_count")),
                WashDurationMinutes = reader.GetInt16(reader.GetOrdinal("wash_duration_minutes")),
                DryDurationMinutes = reader.GetInt16(reader.GetOrdinal("dry_duration_minutes")),
                MaxDaysAhead = reader.GetByte(reader.GetOrdinal("max_days_ahead")),
                DailyLimit = reader.GetByte(reader.GetOrdinal("daily_limit")),
                CancelLimitMinutes = reader.GetInt16(reader.GetOrdinal("cancel_limit_minutes")),
                CheckInBeforeMinutes = reader.GetInt16(reader.GetOrdinal("check_in_before_minutes")),
                CheckInAfterMinutes = reader.GetInt16(reader.GetOrdinal("check_in_after_minutes")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
