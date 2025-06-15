using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete
{
    public sealed class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;


        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DatabaseConnection")
                ?? throw new InvalidOperationException("The DatabaseConnection connection string is missing.");
        }


        /// <inheritdoc />
        public async Task<SqlConnection> OpenAsync(CancellationToken ct = default)
        {
            var connection = new SqlConnection(_connectionString);
            try
            {
                await connection.OpenAsync(ct);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
