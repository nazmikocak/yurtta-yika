using Microsoft.Data.SqlClient;

namespace YurttaYika.Repository.Abstract
{
    /// <summary>
    /// Runs the write operations of one service method in a single database transaction; the connection is returned to
    /// the pool on commit, rollback or disposal.
    /// </summary>
    /// <remarks>A new transaction can be begun after a commit or rollback in the same scope.</remarks>
    public interface IUnitOfWork : IAsyncDisposable
    {
        /// <summary>
        /// The connection of the open transaction.
        /// </summary>
        /// <exception cref="InvalidOperationException">No transaction is open.</exception>
        SqlConnection Connection { get; }

        /// <summary>
        /// The open transaction.
        /// </summary>
        /// <exception cref="InvalidOperationException">No transaction is open.</exception>
        SqlTransaction Transaction { get; }

        /// <summary>
        /// Opens a connection from the pool and begins a transaction on it.
        /// </summary>
        /// <exception cref="InvalidOperationException">A transaction is already open.</exception>
        Task BeginAsync(CancellationToken ct = default);

        /// <summary>
        /// Commits the transaction and returns the connection to the pool.
        /// </summary>
        /// <exception cref="InvalidOperationException">No transaction is open.</exception>
        Task CommitAsync(CancellationToken ct = default);

        /// <summary>
        /// Rolls back the transaction and returns the connection to the pool; never throws, so the exception that caused
        /// the rollback is the one the caller sees.
        /// </summary>
        Task RollbackAsync(CancellationToken ct = default);
    }
}
