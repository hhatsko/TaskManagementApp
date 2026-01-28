namespace TaskManagement.Domain.Interfaces
{
    /// <summary>
    /// Unit of Work pattern interface for coordinating repository operations.
    /// Ensures all changes are saved together as a single transaction.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets the Project repository.
        /// </summary>
        IProjectRepository Projects { get; }

        /// <summary>
        /// Gets the Task repository.
        /// </summary>
        ITaskRepository Tasks { get; }

        /// <summary>
        /// Gets the User repository.
        /// </summary>
        IUserRepository Users { get; }

        /// <summary>
        /// Gets the Comment repository.
        /// </summary>
        ICommentRepository Comments { get; }

        /// <summary>
        /// Saves all changes made in this unit of work to the database.
        /// </summary>
        /// <returns>Number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        Task BeginTransactionAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        Task CommitTransactionAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default
        );
    }
}
