using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Comment entity.
    /// </summary>
    public class CommentRepository : Repository<Domain.Entities.Comment>, ICommentRepository
    {
        public CommentRepository(TaskManagementDbContext context)
            : base(context) { }

        public async Task<IEnumerable<Domain.Entities.Comment>> GetByTaskIdAsync(
            int taskId,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(c => c.TaskId == taskId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Comment>> GetByUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
