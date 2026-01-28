using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;
using DomainTask = TaskManagement.Domain.Entities.Task;

namespace TaskManagement.Application.Services
{
    /// <summary>
    /// Service implementation for task-related business logic.
    /// </summary>
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksByProjectIdAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            // Verify user has access to project
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);

            if (project == null)
                throw new ProjectNotFoundException(projectId);

            project.EnsureCanBeModifiedBy(userId, userRole);

            // Get tasks for project
            var tasks = await _unitOfWork.Tasks.GetByProjectIdAsync(projectId, cancellationToken);
            return tasks.Select(t => t.ToResponseDto());
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(
            CancellationToken cancellationToken = default
        )
        {
            var tasks = await _unitOfWork.Tasks.GetAllAsync(cancellationToken);
            return tasks.Select(t => t.ToResponseDto());
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksByUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default
        )
        {
            var tasks = await _unitOfWork.Tasks.GetByAssignedUserIdAsync(userId, cancellationToken);
            return tasks.Select(t => t.ToResponseDto());
        }

        public async Task<TaskResponseDto> GetTaskByIdAsync(
            int taskId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);

            if (task == null)
                throw new TaskNotFoundException(taskId);

            // Verify user has access to project
            var project = await _unitOfWork.Projects.GetByIdAsync(
                task.ProjectId,
                cancellationToken
            );
            project?.EnsureCanBeModifiedBy(userId, userRole);

            return task.ToResponseDto();
        }

        public async Task<TaskResponseDto> CreateTaskAsync(
            CreateTaskDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            // Verify project exists and user has access
            var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId, cancellationToken);

            if (project == null)
                throw new ProjectNotFoundException(dto.ProjectId);

            project.EnsureCanBeModifiedBy(userId, userRole);

            // Use domain factory method (validation inside)
            var task = DomainTask.Create(
                dto.ProjectId,
                dto.Title,
                dto.Description,
                dto.Priority,
                userId, // assignedToId: assign to creator by default
                dto.DueDate
            );

            // Add to repository
            await _unitOfWork.Tasks.AddAsync(task, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.ToResponseDto();
        }

        public async Task<TaskResponseDto> UpdateTaskAsync(
            UpdateTaskDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(dto.Id, cancellationToken);

            if (task == null)
                throw new TaskNotFoundException(dto.Id);

            // Verify project access
            var project = await _unitOfWork.Projects.GetByIdAsync(
                task.ProjectId,
                cancellationToken
            );
            project?.EnsureCanBeModifiedBy(userId, userRole);

            // Update details (domain logic with validation)
            task.UpdateDetails(dto.Title, dto.Description, dto.Priority, dto.DueDate);

            // Update status if provided (domain logic with workflow validation)
            if (dto.Status.HasValue)
            {
                task.TransitionTo(dto.Status.Value, userRole);
            }

            // Mark as updated
            await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.ToResponseDto();
        }

        public async Task<TaskResponseDto> UpdateTaskStatusAsync(
            UpdateTaskStatusDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId, cancellationToken);

            if (task == null)
                throw new TaskNotFoundException(dto.TaskId);

            // Verify project access
            var project = await _unitOfWork.Projects.GetByIdAsync(
                task.ProjectId,
                cancellationToken
            );
            project?.EnsureCanBeModifiedBy(userId, userRole);

            // Transition status (domain logic with workflow validation)
            task.TransitionTo(dto.NewStatus, userRole);

            // Mark as updated
            await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return task.ToResponseDto();
        }

        public async Task DeleteTaskAsync(
            int taskId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);

            if (task == null)
                throw new TaskNotFoundException(taskId);

            // Verify project access
            var project = await _unitOfWork.Projects.GetByIdAsync(
                task.ProjectId,
                cancellationToken
            );
            project?.EnsureCanBeModifiedBy(userId, userRole);

            // Delete task
            await _unitOfWork.Tasks.DeleteAsync(task, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
