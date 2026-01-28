using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;

namespace TaskManagement.Application.Interfaces
{
    /// <summary>
    /// Service interface for task-related business logic.
    /// </summary>
    public interface ITaskService
    {
        /// <summary>
        /// Creates a new task.
        /// </summary>
        Task<TaskResponseDto> CreateTaskAsync(
            CreateTaskDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets a task by ID with authorization check.
        /// </summary>
        Task<TaskResponseDto> GetTaskByIdAsync(
            int taskId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all tasks for a project.
        /// </summary>
        Task<IEnumerable<TaskResponseDto>> GetTasksByProjectIdAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all tasks assigned to a user (across all projects).
        /// </summary>
        Task<IEnumerable<TaskResponseDto>> GetTasksByUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all tasks (admin only).
        /// </summary>
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Updates an existing task.
        /// </summary>
        Task<TaskResponseDto> UpdateTaskAsync(
            UpdateTaskDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Updates task status.
        /// </summary>
        Task<TaskResponseDto> UpdateTaskStatusAsync(
            UpdateTaskStatusDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Deletes a task.
        /// </summary>
        Task DeleteTaskAsync(
            int taskId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );
    }
}
