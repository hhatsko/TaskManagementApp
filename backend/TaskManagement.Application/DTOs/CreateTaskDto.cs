
using System.Diagnostics.CodeAnalysis;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// DTO for creating a new task.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record CreateTaskDto(
        int ProjectId,
        string Title,
        string? Description,
        Priority Priority,
        DateTime? DueDate
    );
}
