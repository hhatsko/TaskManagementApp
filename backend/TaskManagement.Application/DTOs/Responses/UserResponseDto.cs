namespace TaskManagement.Application.DTOs.Responses
{
    /// <summary>
    /// Response DTO for User entity.
    /// </summary>
    using TaskManagement.Domain.ValueObjects;

    public record UserResponseDto(
        int Id,
        Email Email,
        string FirstName,
        string LastName,
        string Role,
        DateTime CreatedAt
    );
}
