using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for User entity with custom queries.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Gets a user by email address.
        /// </summary>
        Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by email string (for authentication).
        /// </summary>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a user exists with the given email.
        /// </summary>
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all users with a specific role.
        /// </summary>
        Task<IEnumerable<User>> GetByRoleAsync(
            string role,
            CancellationToken cancellationToken = default
        );
    }
}
