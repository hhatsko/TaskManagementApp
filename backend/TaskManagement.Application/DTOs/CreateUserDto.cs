
using System.Diagnostics.CodeAnalysis;
namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// Input DTO for admin user creation.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record CreateUserDto(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string Role
    );
}
