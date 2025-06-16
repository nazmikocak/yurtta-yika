using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class AnnouncementRepository : IAnnouncementRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public AnnouncementRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<Announcement?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_announcement_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AnnouncementMapper.MapSingleAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<List<Announcement>?> GetAllByDormitoryIdAsync(Guid? dormitoryId, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_announcements_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)dormitoryId ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AnnouncementMapper.MapListWithCountsAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountByDormitoryIdAsync(Guid? dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_announcement_count_by_dormitory_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)dormitoryId ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<List<Announcement>?> GetAllByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_announcements_by_user_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AnnouncementMapper.MapListWithReadAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<Announcement> CreateAsync(Announcement announcement, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_announcement", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = announcement.Id;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)announcement.DormitoryId ?? DBNull.Value;
            command.Parameters.Add("@p_author_id", SqlDbType.UniqueIdentifier).Value = announcement.AuthorId;
            command.Parameters.Add("@p_title", SqlDbType.NVarChar, 150).Value = announcement.Title;
            command.Parameters.Add("@p_body", SqlDbType.NVarChar, 2000).Value = announcement.Body;
            command.Parameters.Add("@p_starts_at", SqlDbType.DateTime2).Value = announcement.StartsAt;
            command.Parameters.Add("@p_ends_at", SqlDbType.DateTime2).Value = announcement.EndsAt;
            command.Parameters.Add("@p_sends_email", SqlDbType.Bit).Value = announcement.SendsEmail;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AnnouncementMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_announcement returned no row.");
        }


        /// <inheritdoc />
        public async Task<Announcement> UpdateAsync(Announcement announcement, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_announcement", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = announcement.Id;
            command.Parameters.Add("@p_title", SqlDbType.NVarChar, 150).Value = announcement.Title;
            command.Parameters.Add("@p_body", SqlDbType.NVarChar, 2000).Value = announcement.Body;
            command.Parameters.Add("@p_starts_at", SqlDbType.DateTime2).Value = announcement.StartsAt;
            command.Parameters.Add("@p_ends_at", SqlDbType.DateTime2).Value = announcement.EndsAt;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await AnnouncementMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_announcement returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_announcement", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
