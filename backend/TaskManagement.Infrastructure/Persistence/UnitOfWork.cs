using Microsoft.EntityFrameworkCore.Storage;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure.Persistence
{
    /// <summary>
    /// Unit of Work implementation using EF Core.
    /// Coordinates repository operations and manages transactions.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskManagementDbContext _context;
        private IDbContextTransaction? _transaction;

        // Lazy initialization of repositories
        private IProjectRepository? _projects;
        private ITaskRepository? _tasks;
        private IUserRepository? _users;
        private ICommentRepository? _comments;

        public UnitOfWork(TaskManagementDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets the Project repository (lazy initialized).
        /// </summary>
        public IProjectRepository Projects
        {
            get
            {
                _projects ??= new ProjectRepository(_context);
                return _projects;
            }
        }

        /// <summary>
        /// Gets the Task repository (lazy initialized).
        /// </summary>
        public ITaskRepository Tasks
        {
            get
            {
                _tasks ??= new TaskRepository(_context);
                return _tasks;
            }
        }

        /// <summary>
        /// Gets the User repository (lazy initialized).
        /// </summary>
        public IUserRepository Users
        {
            get
            {
                _users ??= new UserRepository(_context);
                return _users;
            }
        }

        /// <summary>
        /// Gets the Comment repository (lazy initialized).
        /// </summary>
        public ICommentRepository Comments
        {
            get
            {
                _comments ??= new CommentRepository(_context);
                return _comments;
            }
        }

        /// <summary>
        /// Saves all changes made in this unit of work to the database.
        /// </summary>
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                if (_transaction != null)
                {
                    await _transaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Disposes the Unit of Work and releases resources.
        /// </summary>
        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
