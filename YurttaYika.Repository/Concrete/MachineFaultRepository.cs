using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class MachineFaultRepository : IMachineFaultRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public MachineFaultRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<MachineFault?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_machine_fault_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineFaultMapper.MapSingleWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<MachineFault>?> GetAllByDormitoryIdAsync(Guid dormitoryId, MachineFaultStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_machine_faults_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineFaultMapper.MapListWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountByDormitoryIdAsync(Guid dormitoryId, MachineFaultStatus? status, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_machine_fault_count_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<MachineFault> CreateAsync(MachineFault fault, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_machine_fault", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = fault.Id;
            command.Parameters.Add("@p_machine_id", SqlDbType.UniqueIdentifier).Value = fault.MachineId;
            command.Parameters.Add("@p_reported_by_id", SqlDbType.UniqueIdentifier).Value = fault.ReportedById;
            command.Parameters.Add("@p_problem", SqlDbType.NVarChar, 20).Value = fault.Problem.ToString();
            command.Parameters.Add("@p_description", SqlDbType.NVarChar, 500).Value = (object?)fault.Description ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineFaultMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_machine_fault returned no row.");
        }


        /// <inheritdoc />
        public async Task<MachineFault> UpdateAsync(MachineFault fault, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_machine_fault", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = fault.Id;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = fault.Status.ToString();
            command.Parameters.Add("@p_resolved_by_id", SqlDbType.UniqueIdentifier).Value = (object?)fault.ResolvedById ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await MachineFaultMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_machine_fault returned no row.");
        }
    }
}
