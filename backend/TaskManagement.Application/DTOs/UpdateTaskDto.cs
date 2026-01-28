using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// DTO for updating an existing task.
    /// </summary>
    public record UpdateTaskDto(
        int Id,
        string Title,
        string? Description,
        Priority Priority,
        DateTime? DueDate
    )
    {
        /// <summary>
        /// Optional status update for state transitions
        /// </summary>
        public Domain.ValueObjects.TaskStatus? Status { get; init; }
    };
}
