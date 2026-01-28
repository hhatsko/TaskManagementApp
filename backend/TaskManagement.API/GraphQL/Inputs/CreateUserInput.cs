namespace TaskManagement.API.GraphQL.Inputs
{
    public record CreateUserInput(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string Role
    );
}
