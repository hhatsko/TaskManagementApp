namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// Input DTO for user login.
    /// </summary>
    public record LoginDto(string Email, string Password);
}
