namespace TaskManagement.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Task entity with custom queries.
    /// </summary>
    public interface ITaskRepository : IRepository<Entities.Task>
    {
        /// <summary>
        /// Gets all tasks for a specific project.
        /// </summary>
        Task<IEnumerable<Entities.Task>> GetByProjectIdAsync(
            int projectId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all tasks assigned to a specific user.
        /// </summary>
        Task<IEnumerable<Entities.Task>> GetByAssignedUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets tasks by status for a project.
        /// </summary>
        Task<IEnumerable<Entities.Task>> GetByProjectAndStatusAsync(
            int projectId,
            ValueObjects.TaskStatus status,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets a task with all related comments loaded.
        /// </summary>
        Task<Entities.Task?> GetByIdWithCommentsAsync(
            int id,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Checks if a task exists by ID.
        /// </summary>
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    }
}
