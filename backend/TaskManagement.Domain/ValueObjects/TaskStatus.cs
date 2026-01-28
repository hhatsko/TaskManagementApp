namespace TaskManagement.Domain.ValueObjects
{
    /// <summary>
    /// Represents the status of a task in its workflow.
    /// Order matters: Todo (0) -> InProgress (1) -> Done (2)
    /// </summary>
    public enum TaskStatus
    {
        Todo = 0,
        InProgress = 1,
        Done = 2,
    }
}
