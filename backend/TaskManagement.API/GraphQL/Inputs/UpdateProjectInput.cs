namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for updating a project
    /// </summary>
    public record UpdateProjectInput(int Id, string Name, string? Description);
}
