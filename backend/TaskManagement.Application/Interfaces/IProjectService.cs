using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using Task = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Interfaces
{
    /// <summary>
    /// Service interface for project-related business logic.
    /// </summary>
    public interface IProjectService
    {
        /// <summary>
        /// Creates a new project.
        /// </summary>
        Task<ProjectResponseDto> CreateProjectAsync(
            CreateProjectDto dto,
            int userId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets a project by ID with authorization check.
        /// </summary>
        Task<ProjectResponseDto> GetProjectByIdAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all projects for a user.
        /// </summary>
        Task<IEnumerable<ProjectResponseDto>> GetUserProjectsAsync(
            int userId,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Gets all projects (admin only).
        /// </summary>
        Task<IEnumerable<ProjectResponseDto>> GetAllProjectsAsync(
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Updates an existing project.
        /// </summary>
        Task<ProjectResponseDto> UpdateProjectAsync(
            UpdateProjectDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Deletes a project.
        /// </summary>
        Task DeleteProjectAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        );
    }
}
