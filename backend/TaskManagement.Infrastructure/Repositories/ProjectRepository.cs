using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Project entity.
/// </summary>
public class ProjectRepository : Repository<Domain.Entities.Project>, IProjectRepository
{
    public ProjectRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async System.Threading.Tasks.Task<IEnumerable<Domain.Entities.Project>> GetByOwnerIdAsync(int ownerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<Domain.Entities.Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async System.Threading.Tasks.Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
    }
}
