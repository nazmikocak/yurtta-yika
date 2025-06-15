using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class LaundryRoomRepository : ILaundryRoomRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public LaundryRoomRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<LaundryRoom>?> GetAllByDormitoryIdAsync(Guid dormitoryId, DateOnly localDate, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_laundry_rooms_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_local_date", SqlDbType.Date).Value = localDate;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomMapper.MapListWithHoursAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<LaundryRoom?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_laundry_room_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomMapper.MapWithCountsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<LaundryRoom> CreateAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_laundry_room", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = laundryRoom.DormitoryId;
            command.Parameters.Add("@p_name", SqlDbType.NVarChar, 100).Value = laundryRoom.Name;
            command.Parameters.Add("@p_column_count", SqlDbType.TinyInt).Value = laundryRoom.ColumnCount;
            command.Parameters.Add("@p_row_count", SqlDbType.TinyInt).Value = laundryRoom.RowCount;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_laundry_room returned no row.");
        }


        /// <inheritdoc />
        public async Task<LaundryRoom> UpdateAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_laundry_room", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = laundryRoom.Id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = laundryRoom.DormitoryId;
            command.Parameters.Add("@p_name", SqlDbType.NVarChar, 100).Value = laundryRoom.Name;
            command.Parameters.Add("@p_is_active", SqlDbType.Bit).Value = laundryRoom.IsActive;
            command.Parameters.Add("@p_column_count", SqlDbType.TinyInt).Value = laundryRoom.ColumnCount;
            command.Parameters.Add("@p_row_count", SqlDbType.TinyInt).Value = laundryRoom.RowCount;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_laundry_room returned no row.");
        }


        /// <inheritdoc />
        public async Task<LaundryRoom> UpdateRulesAsync(LaundryRoom laundryRoom, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_laundry_room_rules", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = laundryRoom.Id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = laundryRoom.DormitoryId;
            command.Parameters.Add("@p_wash_duration_minutes", SqlDbType.SmallInt).Value = laundryRoom.WashDurationMinutes;
            command.Parameters.Add("@p_dry_duration_minutes", SqlDbType.SmallInt).Value = laundryRoom.DryDurationMinutes;
            command.Parameters.Add("@p_max_days_ahead", SqlDbType.TinyInt).Value = laundryRoom.MaxDaysAhead;
            command.Parameters.Add("@p_daily_limit", SqlDbType.TinyInt).Value = laundryRoom.DailyLimit;
            command.Parameters.Add("@p_cancel_limit_minutes", SqlDbType.SmallInt).Value = laundryRoom.CancelLimitMinutes;
            command.Parameters.Add("@p_check_in_before_minutes", SqlDbType.SmallInt).Value = laundryRoom.CheckInBeforeMinutes;
            command.Parameters.Add("@p_check_in_after_minutes", SqlDbType.SmallInt).Value = laundryRoom.CheckInAfterMinutes;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LaundryRoomMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_laundry_room_rules returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, Guid dormitoryId, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_laundry_room", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
