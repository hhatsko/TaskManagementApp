namespace TaskManagement.API.GraphQL.Inputs;

/// <summary>
/// Input type for user registration
/// </summary>
public record RegisterInput(
    string Email,
    string Password,
    string FirstName,
    string LastName
);
