using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class DormitoryRepository : IDormitoryRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public DormitoryRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<Dormitory>?> GetAllByDistrictIdAsync(Guid districtId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_dormitories_by_district_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_district_id", SqlDbType.UniqueIdentifier).Value = districtId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<(List<Dormitory> Items, int TotalCount)?> GetAllAsync(string? search, Guid? cityId, Guid? districtId, DormitoryStatus? status, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_dormitories", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_city_id", SqlDbType.UniqueIdentifier).Value = (object?)cityId ?? DBNull.Value;
            command.Parameters.Add("@p_district_id", SqlDbType.UniqueIdentifier).Value = (object?)districtId ?? DBNull.Value;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = (object?)status?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapPageAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Dormitory?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_dormitory_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapWithDetailsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<DormitoryStatsResponseDto> GetStatsAsync(CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_dormitory_stats", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await command.ExecuteReaderAsync(ct);
            await reader.ReadAsync(ct);
            return new DormitoryStatsResponseDto
            {
                TotalCount = reader.GetInt32(reader.GetOrdinal("total_count")),
                ActiveCount = reader.GetInt32(reader.GetOrdinal("active_count")),
                SetupCount = reader.GetInt32(reader.GetOrdinal("setup_count")),
                CityCount = reader.GetInt32(reader.GetOrdinal("city_count"))
            };
        }


        /// <inheritdoc />
        public async Task<Dormitory> CreateAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_dormitory", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_district_id", SqlDbType.UniqueIdentifier).Value = dormitory.DistrictId;
            command.Parameters.Add("@p_name", SqlDbType.NVarChar, 150).Value = dormitory.Name;
            command.Parameters.Add("@p_address", SqlDbType.NVarChar, 500).Value = dormitory.Address;
            command.Parameters.Add("@p_card_prefix", SqlDbType.NVarChar, 3).Value = dormitory.CardPrefix;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = dormitory.Status.ToString();

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_dormitory returned no row.");
        }


        /// <inheritdoc />
        public async Task<Dormitory> UpdateAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_dormitory", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = dormitory.Id;
            command.Parameters.Add("@p_district_id", SqlDbType.UniqueIdentifier).Value = dormitory.DistrictId;
            command.Parameters.Add("@p_name", SqlDbType.NVarChar, 150).Value = dormitory.Name;
            command.Parameters.Add("@p_address", SqlDbType.NVarChar, 500).Value = dormitory.Address;
            command.Parameters.Add("@p_card_prefix", SqlDbType.NVarChar, 3).Value = dormitory.CardPrefix;
            command.Parameters.Add("@p_status", SqlDbType.NVarChar, 20).Value = dormitory.Status.ToString();

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_dormitory returned no row.");
        }


        /// <inheritdoc />
        public async Task<Dormitory> UpdateRulesAsync(Dormitory dormitory, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_dormitory_rules", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = dormitory.Id;
            command.Parameters.Add("@p_no_show_limit", SqlDbType.TinyInt).Value = dormitory.NoShowLimit;
            command.Parameters.Add("@p_block_days", SqlDbType.TinyInt).Value = dormitory.BlockDays;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DormitoryMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_dormitory_rules returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_dormitory", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
