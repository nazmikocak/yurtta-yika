using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public UserRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_user_by_id", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapWithMembershipAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_user_by_email", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_email", SqlDbType.NVarChar, 254).Value = email;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapWithMembershipAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<User?> GetByExternalLoginAsync(ExternalProvider provider, string providerUserId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_user_by_external_login", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_provider", SqlDbType.NVarChar, 20).Value = provider.ToString();
            command.Parameters.Add("@p_provider_user_id", SqlDbType.NVarChar, 200).Value = providerUserId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapWithMembershipAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<bool> ExistsByNationalIdHashAsync(string nationalIdHash, Guid? exceptUserId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_exists_user_by_national_id_hash", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_national_id_hash", SqlDbType.NVarChar, 64).Value = nationalIdHash;
            command.Parameters.Add("@p_except_user_id", SqlDbType.UniqueIdentifier).Value = (object?)exceptUserId ?? DBNull.Value;

            return (bool)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<User> CreateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_user", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = user.Id;
            command.Parameters.Add("@p_role", SqlDbType.NVarChar, 20).Value = user.Role.ToString();
            command.Parameters.Add("@p_first_name", SqlDbType.NVarChar, 50).Value = user.FirstName;
            command.Parameters.Add("@p_last_name", SqlDbType.NVarChar, 50).Value = user.LastName;
            command.Parameters.Add("@p_email", SqlDbType.NVarChar, 254).Value = user.Email;
            command.Parameters.Add("@p_password_hash", SqlDbType.NVarChar, 100).Value = (object?)user.PasswordHash ?? DBNull.Value;
            command.Parameters.Add("@p_national_id_hash", SqlDbType.NVarChar, 64).Value = (object?)user.NationalIdHash ?? DBNull.Value;
            command.Parameters.Add("@p_national_id_last_two", SqlDbType.NVarChar, 2).Value = (object?)user.NationalIdLastTwo ?? DBNull.Value;
            command.Parameters.Add("@p_is_email_verified", SqlDbType.Bit).Value = user.IsEmailVerified;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_user returned no row.");
        }


        /// <inheritdoc />
        public async Task<User> UpdateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_user", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = user.Id;
            command.Parameters.Add("@p_first_name", SqlDbType.NVarChar, 50).Value = user.FirstName;
            command.Parameters.Add("@p_last_name", SqlDbType.NVarChar, 50).Value = user.LastName;
            command.Parameters.Add("@p_receives_announcement_emails", SqlDbType.Bit).Value = user.ReceivesAnnouncementEmails;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_user returned no row.");
        }


        /// <inheritdoc />
        public async Task<User> UpdateNationalIdAsync(Guid id, string nationalIdHash, string nationalIdLastTwo, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_user_national_id", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_national_id_hash", SqlDbType.NVarChar, 64).Value = nationalIdHash;
            command.Parameters.Add("@p_national_id_last_two", SqlDbType.NVarChar, 2).Value = nationalIdLastTwo;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_user_national_id returned no row.");
        }


        /// <inheritdoc />
        public async Task<User> UpdatePasswordAsync(Guid id, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_user_password", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_password_hash", SqlDbType.NVarChar, 100).Value = passwordHash;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_user_password returned no row.");
        }


        /// <inheritdoc />
        public async Task<User> VerifyEmailAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_verify_user_email", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_verify_user_email returned no row.");
        }


        /// <inheritdoc />
        public async Task<User> UpdateLastLoginAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_user_last_login", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_user_last_login returned no row.");
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_delete_user", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;

            await command.ExecuteNonQueryAsync(ct);
        }


        /// <inheritdoc />
        public async Task<List<User>?> GetAllAsync(string? search, UserRole? role, Guid? dormitoryId, bool? isActive, string? sort, string? direction, int page, int pageSize, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_users", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_role", SqlDbType.NVarChar, 20).Value = (object?)role?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)dormitoryId ?? DBNull.Value;
            command.Parameters.Add("@p_is_active", SqlDbType.Bit).Value = (object?)isActive ?? DBNull.Value;
            command.Parameters.Add("@p_sort_by", SqlDbType.NVarChar, 30).Value = (object?)sort ?? DBNull.Value;
            command.Parameters.Add("@p_sort_direction", SqlDbType.NVarChar, 4).Value = (object?)direction ?? DBNull.Value;
            command.Parameters.Add("@p_page", SqlDbType.Int).Value = page;
            command.Parameters.Add("@p_page_size", SqlDbType.Int).Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapListWithDormitoryAsync(reader, ct);
        }


        /// <inheritdoc />
        public async Task<int> GetCountAsync(string? search, UserRole? role, Guid? dormitoryId, bool? isActive, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_user_count", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_search", SqlDbType.NVarChar, 100).Value = (object?)search ?? DBNull.Value;
            command.Parameters.Add("@p_role", SqlDbType.NVarChar, 20).Value = (object?)role?.ToString() ?? DBNull.Value;
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)dormitoryId ?? DBNull.Value;
            command.Parameters.Add("@p_is_active", SqlDbType.Bit).Value = (object?)isActive ?? DBNull.Value;

            return (int)(await command.ExecuteScalarAsync(ct))!;
        }


        /// <inheritdoc />
        public async Task<User> UpdateActiveAsync(Guid id, bool isActive, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_update_user_active", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = id;
            command.Parameters.Add("@p_is_active", SqlDbType.Bit).Value = isActive;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_update_user_active returned no row.");
        }


        /// <inheritdoc />
        public async Task<List<User>?> GetAllAnnouncementRecipientsAsync(Guid? dormitoryId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);
            await using var command = new SqlCommand("usp_get_all_announcement_recipients", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_dormitory_id", SqlDbType.UniqueIdentifier).Value = (object?)dormitoryId ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await UserMapper.MapRecipientListAsync(reader, ct);
        }
    }
}
