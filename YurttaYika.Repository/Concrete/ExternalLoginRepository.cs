using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class ExternalLoginRepository : IExternalLoginRepository
    {
        /// <inheritdoc />
        public async Task<ExternalLogin> CreateAsync(ExternalLogin login, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_external_login", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_id", SqlDbType.UniqueIdentifier).Value = login.Id;
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = login.UserId;
            command.Parameters.Add("@p_provider", SqlDbType.NVarChar, 20).Value = login.Provider.ToString();
            command.Parameters.Add("@p_provider_user_id", SqlDbType.NVarChar, 200).Value = login.ProviderUserId;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await ExternalLoginMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_external_login returned no row.");
        }
    }
}
