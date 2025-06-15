using Microsoft.Data.SqlClient;
using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private SqlConnection? _connection;
        private SqlTransaction? _transaction;


        public UnitOfWork(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public SqlConnection Connection
            => _connection ?? throw new InvalidOperationException("Call BeginAsync first.");


        /// <inheritdoc />
        public SqlTransaction Transaction
            => _transaction ?? throw new InvalidOperationException("Call BeginAsync first.");


        /// <inheritdoc />
        public async Task BeginAsync(CancellationToken ct = default)
        {
            if (_connection is not null)
            {
                throw new InvalidOperationException("A transaction is already open.");
            }

            var connection = await _connectionFactory.OpenAsync(ct);
            try
            {
                _transaction = (SqlTransaction)await connection.BeginTransactionAsync(ct);
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }

            _connection = connection;
        }


        /// <inheritdoc />
        public async Task CommitAsync(CancellationToken ct = default)
        {
            try
            {
                await Transaction.CommitAsync(ct);
            }
            finally
            {
                await DisposeAsync();
            }
        }


        /// <inheritdoc />
        public async Task RollbackAsync(CancellationToken ct = default)
        {
            try
            {
                if (_transaction is not null)
                {
                    await _transaction.RollbackAsync(ct);
                }
            }
            catch
            {
                // A rollback fails only when the connection is already broken or the call was cancelled; the database drops
                // the transaction either way.
            }
            finally
            {
                await DisposeAsync();
            }
        }


        /// <inheritdoc />
        public async ValueTask DisposeAsync()
        {
            var transaction = _transaction;
            var connection = _connection;
            _transaction = null;
            _connection = null;

            try
            {
                if (transaction is not null)
                {
                    await transaction.DisposeAsync();
                }
            }
            catch
            {
                // Disposing an unfinished transaction tries a rollback, which fails on a broken connection.
            }

            if (connection is not null)
            {
                await connection.DisposeAsync();
            }
        }
    }
}
