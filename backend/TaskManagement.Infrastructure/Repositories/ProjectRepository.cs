using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Project entity.
    /// </summary>
    public class ProjectRepository : Repository<Domain.Entities.Project>, IProjectRepository
    {
        public ProjectRepository(TaskManagementDbContext context)
            : base(context) { }

        public override async Task<Domain.Entities.Project?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public override async Task<IEnumerable<Domain.Entities.Project>> GetAllAsync(
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Include(p => p.Owner)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Project>> GetByOwnerIdAsync(
            int ownerId,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Where(p => p.OwnerId == ownerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Domain.Entities.Project?> GetByIdWithTasksAsync(
            int id,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
        }
    }
}
