using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class MachineFaultMapper
    {
        internal static async Task<MachineFault?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        internal static async Task<MachineFault?> MapSingleWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapDetails(reader) : null;


        internal static async Task<List<MachineFault>?> MapListWithDetailsAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<MachineFault>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapDetails(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static MachineFault MapDetails(SqlDataReader reader)
        {
            var fault = Map(reader);
            fault.Machine = new Machine
            {
                Id = fault.MachineId,
                LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                Code = reader.GetString(reader.GetOrdinal("machine_code")),
                Type = Enum.Parse<MachineType>(reader.GetString(reader.GetOrdinal("machine_type"))),
                LaundryRoom = new LaundryRoom
                {
                    Id = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                    DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                    Name = reader.GetString(reader.GetOrdinal("laundry_room_name"))
                }
            };
            fault.ReportedBy = new User
            {
                Id = fault.ReportedById,
                Role = Enum.Parse<UserRole>(reader.GetString(reader.GetOrdinal("reporter_role"))),
                FirstName = reader.GetString(reader.GetOrdinal("reporter_first_name")),
                LastName = reader.GetString(reader.GetOrdinal("reporter_last_name")),
                Email = reader.GetString(reader.GetOrdinal("reporter_email"))
            };
            return fault;
        }


        private static MachineFault Map(SqlDataReader reader)
        {
            return new MachineFault
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                MachineId = reader.GetGuid(reader.GetOrdinal("machine_id")),
                ReportedById = reader.GetGuid(reader.GetOrdinal("reported_by_id")),
                Problem = Enum.Parse<MachineProblem>(reader.GetString(reader.GetOrdinal("problem"))),
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                Status = Enum.Parse<MachineFaultStatus>(reader.GetString(reader.GetOrdinal("status"))),
                ResolvedById = reader.IsDBNull(reader.GetOrdinal("resolved_by_id")) ? null : reader.GetGuid(reader.GetOrdinal("resolved_by_id")),
                ResolvedAt = reader.IsDBNull(reader.GetOrdinal("resolved_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("resolved_at")), DateTimeKind.Utc),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
