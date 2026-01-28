namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Thrown when a requested task cannot be found.
    /// </summary>
    public class TaskNotFoundException : DomainException
    {
        public int TaskId { get; }

        public TaskNotFoundException(int taskId)
            : base($"Task with ID {taskId} was not found")
        {
            TaskId = taskId;
        }
    }
}
