using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class MachineRepository : IMachineRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public MachineRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<Machine>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, Guid dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_machines_by_laundry_room_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Machine?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_machine_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Machine> CreateAsync(Machine machine, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_machine", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = machine.LaundryRoomId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_code", SqlDbType.NVarChar, 10).Value = machine.Code;
            command.Parameters.Add("@p_type", SqlDbType.NVarChar, 20).Value = machine.Type.ToString();
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = machine.Status.ToString();
            command.Parameters.Add("@p_brand_model", SqlDbType.NVarChar, 100).Value = (object?)machine.BrandModel ?? DBNull.Value;
            command.Parameters.Add("@p_capacity_kg", SqlDbType.TinyInt).Value = (object?)machine.CapacityKg ?? DBNull.Value;
            command.Parameters.Add("@p_note", SqlDbType.NVarChar, 500).Value = (object?)machine.Note ?? DBNull.Value;
            command.Parameters.Add("@p_column_index", SqlDbType.TinyInt).Value = machine.ColumnIndex;
            command.Parameters.Add("@p_row_index", SqlDbType.TinyInt).Value = machine.RowIndex;
            command.Parameters.Add("@p_stack_level", SqlDbType.TinyInt).Value = machine.StackLevel;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_machine returned no row.");
        }


        /// <inheritdoc />
        public async Task<Machine> UpdateAsync(Machine machine, Guid dormitoryId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_machine", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = machine.Id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_code", SqlDbType.NVarChar, 10).Value = machine.Code;
            command.Parameters.Add("@p_type", SqlDbType.NVarChar, 20).Value = machine.Type.ToString();
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = machine.Status.ToString();
            command.Parameters.Add("@p_brand_model", SqlDbType.NVarChar, 100).Value = (object?)machine.BrandModel ?? DBNull.Value;
            command.Parameters.Add("@p_capacity_kg", SqlDbType.TinyInt).Value = (object?)machine.CapacityKg ?? DBNull.Value;
            command.Parameters.Add("@p_note", SqlDbType.NVarChar, 500).Value = (object?)machine.Note ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_machine returned no row.");
        }


        /// <inheritdoc />
        public async Task<List<Machine>> UpdatePositionsAsync(Guid laundryRoomId, Guid dormitoryId, List<Machine> machines, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_machine_positions", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_positions", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(machines.Select(machine => new
            {
                id = machine.Id,
                columnIndex = machine.ColumnIndex,
                rowIndex = machine.RowIndex,
                stackLevel = machine.StackLevel
            }));

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineMapper.MapListAsync(reader, ct) ?? [];
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, Guid dormitoryId, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_machine", unitOfWork.Connection, unitOfWork.Transaction)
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
