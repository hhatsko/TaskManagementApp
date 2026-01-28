namespace TaskManagement.API.GraphQL.Inputs
{
    public record UpdateUserInput(
        int Id,
        string? Email,
        string? Password,
        string? FirstName,
        string? LastName,
        string? Role
    );
}
