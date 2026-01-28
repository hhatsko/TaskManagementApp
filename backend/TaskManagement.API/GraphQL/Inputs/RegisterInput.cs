using System.Diagnostics.CodeAnalysis;

namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for user registration
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record RegisterInput(string Email, string Password, string FirstName, string LastName);
}
