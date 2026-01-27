using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for updating task status.
/// </summary>
public record UpdateTaskStatusDto(
    int TaskId,
    Domain.ValueObjects.TaskStatus NewStatus
);
