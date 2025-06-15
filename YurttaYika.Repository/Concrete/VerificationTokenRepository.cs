using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Mappers;

namespace YurttaYika.Repository.Concrete
{
    public sealed class VerificationTokenRepository : IVerificationTokenRepository
    {
        /// <inheritdoc />
        public async Task<VerificationToken> CreateAsync(VerificationToken token, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_insert_verification_token", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = token.UserId;
            command.Parameters.Add("@p_purpose", SqlDbType.NVarChar, 20).Value = token.Purpose.ToString();
            command.Parameters.Add("@p_token_hash", SqlDbType.NVarChar, 64).Value = token.TokenHash;
            command.Parameters.Add("@p_expires_at", SqlDbType.DateTime2).Value = token.ExpiresAt;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await VerificationTokenMapper.MapSingleAsync(reader, ct)
                ?? throw new InvalidOperationException("usp_insert_verification_token returned no row.");
        }


        /// <inheritdoc />
        public async Task<VerificationToken?> UseAsync(string tokenHash, VerificationPurpose purpose, DateTime now, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_use_verification_token", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_token_hash", SqlDbType.NVarChar, 64).Value = tokenHash;
            command.Parameters.Add("@p_purpose", SqlDbType.NVarChar, 20).Value = purpose.ToString();
            command.Parameters.Add("@p_now", SqlDbType.DateTime2).Value = now;

            await using var reader = await command.ExecuteReaderAsync(ct);
            return await VerificationTokenMapper.MapSingleAsync(reader, ct);
        }
    }
}
