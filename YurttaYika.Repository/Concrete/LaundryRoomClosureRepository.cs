using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class LaundryRoomClosureRepository : ILaundryRoomClosureRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public LaundryRoomClosureRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoomClosure>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, DateOnly fromDate, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_laundry_room_closures_by_laundry_room_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_from_date", SqlDbType.Date).Value = fromDate;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomClosureMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<LaundryRoomClosure> CreateAsync(LaundryRoomClosure closure, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_laundry_room_closure", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = closure.LaundryRoomId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_closed_on", SqlDbType.Date).Value = closure.ClosedOn;
            command.Parameters.Add("@p_reason", SqlDbType.NVarChar, 200).Value = closure.Reason;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomClosureMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_laundry_room_closure returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_laundry_room_closure", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
