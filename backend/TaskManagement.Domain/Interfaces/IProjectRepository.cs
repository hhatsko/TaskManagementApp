using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Project entity with custom queries.
    /// </summary>
    public interface IProjectRepository : IRepository<Project>
    {
        /// <summary>
        /// Gets all projects owned by a specific user.
        /// </summary>
        Task<IEnumerable<Project>> GetByOwnerIdAsync(
            int ownerId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets a project with all related tasks loaded.
        /// </summary>
        Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a project exists by ID.
        /// </summary>
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    }
}
