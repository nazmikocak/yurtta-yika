using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class LayoutItemRepository : ILayoutItemRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public LayoutItemRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<LayoutItem>?> GetAllByLaundryRoomIdAsync(Guid laundryRoomId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_layout_items_by_laundry_room_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await LayoutItemMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task BulkCreateAsync(List<LayoutItem> items, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_bulk_insert_layout_items", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_items", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(items.Select(item => new
            {
                id = item.Id,
                laundryRoomId = item.LaundryRoomId,
                type = item.Type.ToString(),
                columnIndex = item.ColumnIndex,
                rowIndex = item.RowIndex,
                wall = item.Wall?.ToString(),
                wallIndex = item.WallIndex
            }));

            await command.ExecuteNonQueryAsync(ct);
        }


        /// <inheritdoc />
        public async Task DeleteByLaundryRoomIdAsync(Guid laundryRoomId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_layout_items_by_laundry_room_id", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_laundry_room_id", SqlDbType.UniqueIdentifier).Value = laundryRoomId;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
