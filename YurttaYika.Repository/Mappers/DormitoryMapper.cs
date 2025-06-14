using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Mappers;

internal static class DormitoryMapper
{
    public static async Task<Dormitory?> ToDormitoryAsync(SqlDataReader reader, CancellationToken ct)
        => await reader.ReadAsync(ct) ? Read(reader) : null;


    public static async Task<List<Dormitory>?> ToDormitoriesAsync(SqlDataReader reader, CancellationToken ct)
    {
        var items = new List<Dormitory>();
        while (await reader.ReadAsync(ct))
        {
            items.Add(Read(reader));
        }

        return items.Count > 0 ? items : null;
    }


    private static Dormitory Read(SqlDataReader reader)
    {
        return new Dormitory
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            DistrictId = reader.GetGuid(reader.GetOrdinal("district_id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Address = reader.GetString(reader.GetOrdinal("address")),
            CardPrefix = reader.GetString(reader.GetOrdinal("card_prefix")),
            Status = Enum.Parse<DormitoryStatus>(reader.GetString(reader.GetOrdinal("status"))),
            NoShowLimit = reader.GetByte(reader.GetOrdinal("no_show_limit")),
            BlockDays = reader.GetByte(reader.GetOrdinal("block_days")),
            CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Utc),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("updated_at")), DateTimeKind.Utc),
            DeletedAt = reader.IsDBNull(reader.GetOrdinal("deleted_at")) ? null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("deleted_at")), DateTimeKind.Utc)
        };
    }
}
