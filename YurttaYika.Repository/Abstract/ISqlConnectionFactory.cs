using Microsoft.Data.SqlClient;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Opens connections to the application database.
    /// </summary>
    public interface ISqlConnectionFactory
    {
        /// <summary>
        /// Opens a connection from the pool; the caller disposes it.
        /// </summary>
        Task<SqlConnection> OpenAsync(CancellationToken ct = default);
    }
}
