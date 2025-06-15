using System.Data;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class LaundryRoomHourRepository : ILaundryRoomHourRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public LaundryRoomHourRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoomHour>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_laundry_room_hours_by_laundry_room_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomHourMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task BulkCreateAsync(List<LaundryRoomHour> hours, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_bulk_insert_laundry_room_hours", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_hours", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(hours.Select(hour => new
            {
                id = hour.Id,
                laundryRoomId = hour.LaundryRoomId,
                dayOfWeek = (int)hour.DayOfWeek,
                opensAt = hour.OpensAt.ToString("HH:mm", CultureInfo.InvariantCulture),
                closesAt = hour.ClosesAt.ToString("HH:mm", CultureInfo.InvariantCulture)
            }));

            await command.ExecuteNonQueryAsync(ct);
        }


        /// <inheritdoc />
        public async Task DeleteByLaundryRoomIdAsync(Guid laundryRoomId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_laundry_room_hours_by_laundry_room_id", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
