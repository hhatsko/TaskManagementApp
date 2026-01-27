using TaskManagement.Application.DTOs;
using DomainTask = TaskManagement.Domain.Entities.Task;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Service interface for task-related business logic.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Creates a new task.
    /// </summary>
    Task<DomainTask> CreateTaskAsync(CreateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task by ID with authorization check.
    /// </summary>
    Task<DomainTask> GetTaskByIdAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all tasks for a project.
    /// </summary>
    Task<IEnumerable<DomainTask>> GetTasksByProjectIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    Task<DomainTask> UpdateTaskAsync(UpdateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates task status.
    /// </summary>
    Task<DomainTask> UpdateTaskStatusAsync(UpdateTaskStatusDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a task.
    /// </summary>
    Task DeleteTaskAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);
}
