using System.Data;
using Microsoft.Data.SqlClient;
using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete
{
    public sealed class AnnouncementReadRepository : IAnnouncementReadRepository
    {
        /// <inheritdoc />
        public async Task BulkCreateAsync(Guid userId, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await using var command = new SqlCommand("usp_bulk_insert_announcement_reads", unitOfWork.Connection, unitOfWork.Transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@p_user_id", SqlDbType.UniqueIdentifier).Value = userId;

            await command.ExecuteNonQueryAsync(ct);
        }
    }
}
