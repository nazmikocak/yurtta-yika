using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class AttendantRepository : IAttendantRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public AttendantRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<(List<Attendant> Items, int TotalCount)?> GetAllByDormitoryIdAsync(Guid dormitoryId, string? search, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_attendants_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AttendantMapper.MapPageAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Attendant?> GetByIdAsync(Guid id, Guid dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_attendant_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = dormitoryId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AttendantMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Attendant?> GetByCardKeyAsync(string cardKey, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_attendant_by_card_key", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_card_key", SqlDbType.NVarChar, 64).Value = cardKey;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AttendantMapper.MapSingleAsync(reader, ct);
        }
    }
}
