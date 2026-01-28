namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// Input DTO for admin user update.
    /// </summary>
    public record UpdateUserDto(
        int Id,
        string? Email,
        string? Password,
        string? FirstName,
        string? LastName,
        string? Role
    );
}
