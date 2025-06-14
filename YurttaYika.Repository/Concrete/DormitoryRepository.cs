using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete;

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
        return await DormitoryMapper.ToDormitoriesAsync(reader, ct);
    }
}
