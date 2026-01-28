namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for user login
    /// </summary>
    public record LoginInput(string Email, string Password);
}
