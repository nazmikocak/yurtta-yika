using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers
{
    internal static class MachineMapper
    {
        internal static async Task<Machine?> MapSingleAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? Map(reader) : null;


        /// <summary>
        /// Reads a machine together with the laundry room it stands in.
        /// </summary>
        internal static async Task<Machine?> MapWithLaundryRoomAsync(SqlDataReader reader, CancellationToken ct)
            => await reader.ReadAsync(ct) ? MapLaundryRoom(reader) : null;


        internal static async Task<List<Machine>?> MapListWithLaundryRoomAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Machine>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(MapLaundryRoom(reader));
            }

            return items.Count > 0 ? items : null;
        }


        internal static async Task<List<Machine>?> MapListAsync(SqlDataReader reader, CancellationToken ct)
        {
            var items = new List<Machine>();
            while (await reader.ReadAsync(ct))
            {
                items.Add(Map(reader));
            }

            return items.Count > 0 ? items : null;
        }


        private static Machine MapLaundryRoom(SqlDataReader reader)
        {
            var machine = Map(reader);
            machine.LaundryRoom = new LaundryRoom
            {
                Id = machine.LaundryRoomId,
                DormitoryId = reader.GetGuid(reader.GetOrdinal("dormitory_id")),
                Name = reader.GetString(reader.GetOrdinal("laundry_room_name"))
            };
            return machine;
        }


        private static Machine Map(SqlDataReader reader)
        {
            return new Machine
            {
                Id = reader.GetGuid(reader.GetOrdinal("id")),
                LaundryRoomId = reader.GetGuid(reader.GetOrdinal("laundry_room_id")),
                Code = reader.GetString(reader.GetOrdinal("code")),
                Type = Enum.Parse<MachineType>(reader.GetString(reader.GetOrdinal("type"))),
                Status = Enum.Parse<MachineStatus>(reader.GetString(reader.GetOrdinal("status"))),
                BrandModel = reader.IsDBNull(reader.GetOrdinal("brand_model")) ? null : reader.GetString(reader.GetOrdinal("brand_model")),
                CapacityKg = reader.IsDBNull(reader.GetOrdinal("capacity_kg")) ? null : reader.GetByte(reader.GetOrdinal("capacity_kg")),
                Note = reader.IsDBNull(reader.GetOrdinal("note")) ? null : reader.GetString(reader.GetOrdinal("note")),
                ColumnIndex = reader.GetByte(reader.GetOrdinal("column_index")),
                RowIndex = reader.GetByte(reader.GetOrdinal("row_index")),
                StackLevel = reader.GetByte(reader.GetOrdinal("stack_level")),
                CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
            };
        }
    }
}
