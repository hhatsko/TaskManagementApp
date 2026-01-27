using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for updating an existing task.
/// </summary>
public record UpdateTaskDto(
    int Id,
    string Title,
    string? Description,
    Priority Priority,
    DateTime? DueDate
);
