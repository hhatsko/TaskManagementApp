namespace TaskManagement.Application.DTOs;

/// <summary>
/// Input DTO for user registration.
/// </summary>
public record RegisterDto(
    string Email,
    string Password,
    string FirstName,
    string LastName
);
