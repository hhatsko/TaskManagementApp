namespace TaskManagement.Domain.ValueObjects
{
    /// <summary>
    /// Represents the priority level of a task.
    /// Order: Low (0) -> Medium (1) -> High (2) -> Critical (3)
    /// </summary>
    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3,
    }
}
