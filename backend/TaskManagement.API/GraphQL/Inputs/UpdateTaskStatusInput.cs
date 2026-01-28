namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for updating task status
    /// </summary>
    public record UpdateTaskStatusInput(int TaskId, string NewStatus);
}
