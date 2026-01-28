namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for updating a task
    /// </summary>
    public record UpdateTaskInput(
        int Id,
        string Title,
        string? Description,
        string Priority,
        DateTime? DueDate
    );
}
