using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Task entity.
    /// </summary>
    public class TaskRepository : Repository<Domain.Entities.Task>, ITaskRepository
    {
        public TaskRepository(TaskManagementDbContext context)
            : base(context) { }

        public async Task<IEnumerable<Domain.Entities.Task>> GetByProjectIdAsync(
            int projectId,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Task>> GetByAssignedUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(t => t.AssignedToId == userId)
                .OrderBy(t => t.DueDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Task>> GetByProjectAndStatusAsync(
            int projectId,
            Domain.ValueObjects.TaskStatus status,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(t => t.ProjectId == projectId && t.Status == status)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Domain.Entities.Task?> GetByIdWithCommentsAsync(
            int id,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(t => t.Id == id, cancellationToken);
        }
    }
}
