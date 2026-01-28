using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Generic repository implementation using EF Core.
    /// </summary>
    /// <typeparam name="T">Domain entity type</typeparam>
    public class Repository<T> : IRepository<T>
        where T : class
    {
        protected readonly TaskManagementDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(TaskManagementDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync(
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public virtual async Task<T> AddAsync(
            T entity,
            CancellationToken cancellationToken = default
        )
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        public virtual async Task UpdateAsync(
            T entity,
            CancellationToken cancellationToken = default
        )
        {
            _dbSet.Update(entity);
            await Task.CompletedTask; // EF Core Update is synchronous
        }

        public virtual async Task DeleteAsync(
            T entity,
            CancellationToken cancellationToken = default
        )
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask; // EF Core Remove is synchronous
        }
    }
}
