using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class DistrictRepository : IDistrictRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public DistrictRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<District>?> GetLookupsAsync(Guid? cityId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_district_lookups", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_city_id", SqlDbType.UniqueIdentifier).Value = (object?)cityId ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await DistrictMapper.MapListAsync(reader, ct);
        }
    }
}
