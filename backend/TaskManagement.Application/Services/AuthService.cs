using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using BCrypt.Net;

namespace TaskManagement.Application.Services;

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

    public async Task<User> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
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

    public async Task<User> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        // Check if user exists
        var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
        var existingUser = users.FirstOrDefault(u => u.Email.Value.ToLower() == dto.Email.ToLower());

        if (existingUser != null)
            throw new InvalidOperationException("User with this email already exists");

        // Hash password and create user
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var user = User.Create(dto.Email, hashedPassword, dto.FirstName, dto.LastName);

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
    }
}
