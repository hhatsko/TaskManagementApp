using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for User entity.
    /// </summary>
    public class UserRepository : Repository<Domain.Entities.User>, IUserRepository
    {
        public UserRepository(TaskManagementDbContext context)
            : base(context) { }

        public async Task<Domain.Entities.User?> GetByEmailAsync(
            Email email,
            CancellationToken cancellationToken = default
        )
        {
            return await GetByEmailAsync(email.Value, cancellationToken);
        }

        public async Task<Domain.Entities.User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default
        )
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await _dbSet.FirstOrDefaultAsync(
                u => u.Email.Value == normalizedEmail,
                cancellationToken
            );
        }

        public async Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default
        )
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await _dbSet.AnyAsync(u => u.Email.Value == normalizedEmail, cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.User>> GetByRoleAsync(
            string role,
            CancellationToken cancellationToken = default
        )
        {
            return await _dbSet
                .Where(u => u.Role == role)
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ToListAsync(cancellationToken);
        }
    }
}
