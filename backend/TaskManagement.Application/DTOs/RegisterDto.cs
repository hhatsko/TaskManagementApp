
using System.Diagnostics.CodeAnalysis;
namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// Input DTO for user registration.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record RegisterDto(string Email, string Password, string FirstName, string LastName);
}
