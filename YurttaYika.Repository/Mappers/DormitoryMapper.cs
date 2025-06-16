using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class DormitoryMapper
    {
        internal static async Task<Dormitory?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<List<Dormitory>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Dormitory>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        /// <summary>
        /// Reads a dormitory together with its district, manager and counts.
        /// </summary>
        internal static async Task<Dormitory?> MapWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapDetails(reader) : null;


        internal static async Task<List<Dormitory>?> MapListWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Dormitory>();
            while (await reader.ReadAsync(ct))
            {
                var dormitory = MapDetails(reader);
                dormitory.FaultyMachineCount = reader.GetInt32(reader.GetOrdinal("faulty_machine_count"));
                dormitory.MonthlyAppointmentCount = reader.GetInt32(reader.GetOrdinal("monthly_appointment_count"));
                items.Add(dormitory);
            }

            return items.Count > 0 ? items : null;
        }


        private static Dormitory MapDetails(SqlDataReader reader)
        {
            var dormitory = Map(reader);
            var cityId = reader.GetGuid(reader.GetOrdinal("city_id"));
            dormitory.StudentCount = reader.GetInt32(reader.GetOrdinal("student_count"));
            dormitory.LaundryRoomCount = reader.GetInt32(reader.GetOrdinal("laundry_room_count"));
            dormitory.MachineCount = reader.GetInt32(reader.GetOrdinal("machine_count"));
            dormitory.District = new District
            {
                Id = dormitory.DistrictId,
                CityId = cityId,
                Name = reader.GetString(reader.GetOrdinal("district_name")),
                City = new City { Id = cityId, Name = reader.GetString(reader.GetOrdinal("city_name")) }
            };
            dormitory.Manager = reader.IsDBNull(reader.GetOrdinal("manager_id")) ? null : new User
            {
                Id = reader.GetGuid(reader.GetOrdinal("manager_id")),
                Role = UserRole.DormitoryManager,
                FirstName = reader.GetString(reader.GetOrdinal("manager_first_name")),
                LastName = reader.GetString(reader.GetOrdinal("manager_last_name")),
                Email = reader.GetString(reader.GetOrdinal("manager_email")),
                HasJoined = reader.GetBoolean(reader.GetOrdinal("manager_has_joined"))
            };
            return dormitory;
        }


        private static Dormitory Map(SqlDataReader reader)
        {
            return new Dormitory
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                DistrictId = reader.GetGuid(reader.GetOrdinal("district_id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Address = reader.GetString(reader.GetOrdinal("address")),
                CardPrefix = reader.GetString(reader.GetOrdinal("card_prefix")),
                Status = Enum.Parse<DormitoryStatus>(reader.GetString(reader.GetOrdinal("status"))),
                NoShowLimit = reader.GetByte(reader.GetOrdinal("no_show_limit")),
                BlockDays = reader.GetByte(reader.GetOrdinal("block_days")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
