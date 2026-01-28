using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    /// <summary>
    /// Service interface for authentication-related business logic.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Updates an existing user (admin only).
        /// </summary>
        Task<User?> UpdateUserAsync(
            UpdateUserDto dto,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Deletes a user by ID (admin only).
        /// </summary>
        Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Authenticates a user with email and password.
        /// </summary>
        Task<User?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Registers a new user.
        /// </summary>
        Task<User?> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by ID.
        /// </summary>
        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all users (admin only).
        /// </summary>
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Creates a new user (admin only).
        /// </summary>
        Task<User?> CreateUserAsync(
            CreateUserDto dto,
            CancellationToken cancellationToken = default
        );
    }
}
