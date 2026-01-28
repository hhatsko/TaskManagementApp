using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Comment entity with custom queries.
    /// </summary>
    public interface ICommentRepository : IRepository<Comment>
    {
        /// <summary>
        /// Gets all comments for a specific task.
        /// </summary>
        Task<IEnumerable<Comment>> GetByTaskIdAsync(
            int taskId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all comments by a specific user.
        /// </summary>
        Task<IEnumerable<Comment>> GetByUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        );
    }
}
