namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for creating a project
    /// </summary>
    public record CreateProjectInput(string Name, string? Description);
}
