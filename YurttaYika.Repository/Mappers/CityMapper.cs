using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers;

internal static class CityMapper
{
    public static async Task<City?> ToCityAsync(SqlDataReader reader, CancellationToken ct)
        => await reader.ReadAsync(ct) ? Read(reader) : null;


    public static async Task<List<City>?> ToCitiesAsync(SqlDataReader reader, CancellationToken ct)
    {
        var items = new List<City>();
        while (await reader.ReadAsync(ct))
        {
            items.Add(Read(reader));
        }

        return items.Count > 0 ? items : null;
    }


    private static City Read(SqlDataReader reader)
    {
        return new City
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
            DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
        };
    }
}
