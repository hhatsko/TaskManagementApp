using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services
{
    /// <summary>
    /// Service implementation for authentication-related business logic.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> UpdateUserAsync(
            UpdateUserDto dto,
            CancellationToken cancellationToken = default
        )
        {
            var user = await _unitOfWork.Users.GetByIdAsync(dto.Id, cancellationToken);
            if (user == null)
                throw new InvalidOperationException($"User with ID {dto.Id} not found");

            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                user.UpdateDetails(dto.FirstName, user.LastName, user.Email.Value);
            if (!string.IsNullOrWhiteSpace(dto.LastName))
                user.UpdateDetails(user.FirstName, dto.LastName, user.Email.Value);
            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.UpdateDetails(user.FirstName, user.LastName, dto.Email);
            if (!string.IsNullOrWhiteSpace(dto.Role))
                user.ChangeRole(dto.Role, -1); // -1: system/admin
            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.UpdatePassword(BCrypt.Net.BCrypt.HashPassword(dto.Password));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<bool> DeleteUserAsync(
            int id,
            CancellationToken cancellationToken = default
        )
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);
            if (user == null)
                throw new InvalidOperationException($"User with ID {id} not found");

            await _unitOfWork.Users.DeleteAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<User?> CreateUserAsync(
            CreateUserDto dto,
            CancellationToken cancellationToken = default
        )
        {
            // Check if user exists
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
            var existingUser = users.FirstOrDefault(u =>
                u.Email.Value.ToLower() == dto.Email.ToLower()
            );
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            // Hash password and create user with role
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = User.Create(
                dto.Email,
                hashedPassword,
                dto.FirstName,
                dto.LastName,
                dto.Role
            );

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task<User?> LoginAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default
        )
        {
            // Find user by email
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
            var user = users.FirstOrDefault(u => u.Email.Value.ToLower() == dto.Email.ToLower());

            if (user == null)
                throw new UnauthorizedAccessException("Invalid email or password");

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password");

            return user;
        }

        public async Task<User?> RegisterAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default
        )
        {
            // Check if user exists
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
            var existingUser = users.FirstOrDefault(u =>
                u.Email.Value.ToLower() == dto.Email.ToLower()
            );

            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            // Hash password and create user
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = User.Create(dto.Email, hashedPassword, dto.FirstName, dto.LastName);

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task<User?> GetUserByIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        )
        {
            return await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(
            CancellationToken cancellationToken = default
        )
        {
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
            return users.Select(u => u.ToResponseDto());
        }
    }
}
