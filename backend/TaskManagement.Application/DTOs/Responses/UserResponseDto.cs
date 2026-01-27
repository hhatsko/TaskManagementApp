namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for User entity.
/// </summary>
public record UserResponseDto(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    DateTime CreatedAt
);
