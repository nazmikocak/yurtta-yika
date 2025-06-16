using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class ContactMessageRepository : IContactMessageRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public ContactMessageRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<List<ContactMessage>?> GetAllAsync(string? search, ContactTopic? topic, bool? isRead, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_contact_messages", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_topic", SqlDbType.NVarChar, 20).Value = (object?)topic?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_is_read", SqlDbType.Bit).Value = (object?)isRead ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await ContactMessageMapper.MapListAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountAsync(string? search, ContactTopic? topic, bool? isRead, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_contact_message_count", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_topic", SqlDbType.NVarChar, 20).Value = (object?)topic?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_is_read", SqlDbType.Bit).Value = (object?)isRead ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_contact_message_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await ContactMessageMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<ContactMessage> CreateAsync(ContactMessage message, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_contact_message", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = message.Id;
            command.Parameters.Add("@p_topic", SqlDbType.NVarChar, 20).Value = message.Topic.ToString();
            command.Parameters.Add("@p_full_name", SqlDbType.NVarChar, 100).Value = message.FullName;
            command.Parameters.Add("@p_email", SqlDbType.NVarChar, 254).Value = message.Email;
            command.Parameters.Add("@p_dormitory_name", SqlDbType.NVarChar, 150).Value = (object?)message.DormitoryName ?? DBNull.Value;
            command.Parameters.Add("@p_location", SqlDbType.NVarChar, 100).Value = (object?)message.Location ?? DBNull.Value;
            command.Parameters.Add("@p_message", SqlDbType.NVarChar, 1000).Value = message.Message;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await ContactMessageMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_contact_message returned no row.");
        }


        /// <inheritdoc />
        public async Task<ContactMessage> UpdateAsync(ContactMessage message, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_contact_message", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = message.Id;
            command.Parameters.Add("@p_read_at", SqlDbType.DateTime2).Value = (object?)message.ReadAt ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await ContactMessageMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_contact_message returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_contact_message", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
