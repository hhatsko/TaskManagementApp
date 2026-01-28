using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;
using Task = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Services
{
    /// <summary>
    /// Service implementation for project-related business logic.
    /// </summary>
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetUserProjectsAsync(
            int userId,
            CancellationToken cancellationToken = default
        )
        {
            var projects = await _unitOfWork.Projects.GetByOwnerIdAsync(userId, cancellationToken);
            return projects.Select(p => p.ToResponseDto());
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllProjectsAsync(
            CancellationToken cancellationToken = default
        )
        {
            var projects = await _unitOfWork.Projects.GetAllAsync(cancellationToken);
            return projects.Select(p => p.ToResponseDto());
        }

        public async Task<ProjectResponseDto> GetProjectByIdAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);

            if (project == null)
                throw new ProjectNotFoundException(projectId);

            // Authorization check
            project.EnsureCanBeModifiedBy(userId, userRole);

            return project.ToResponseDto();
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(
            CreateProjectDto dto,
            int ownerId,
            CancellationToken cancellationToken = default
        )
        {
            // Use domain factory method (validation inside)
            var project = Domain.Entities.Project.Create(ownerId, dto.Name, dto.Description);

            // Add to repository
            await _unitOfWork.Projects.AddAsync(project, cancellationToken);

            // Save changes (Unit of Work coordinates)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Reload project with Owner included to avoid null reference
            var projectWithOwner = await _unitOfWork.Projects.GetByIdAsync(
                project.Id,
                cancellationToken
            );
            return projectWithOwner!.ToResponseDto();
        }

        public async Task<ProjectResponseDto> UpdateProjectAsync(
            UpdateProjectDto dto,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(dto.Id, cancellationToken);

            if (project == null)
                throw new ProjectNotFoundException(dto.Id);

            // Authorization check (domain logic)
            project.EnsureCanBeModifiedBy(userId, userRole);

            // Update details (domain logic with validation)
            project.UpdateDetails(dto.Name, dto.Description);

            // Mark as updated
            await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return project.ToResponseDto();
        }

        public async Task DeleteProjectAsync(
            int projectId,
            int userId,
            string? userRole,
            CancellationToken cancellationToken = default
        )
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);

            if (project == null)
                throw new ProjectNotFoundException(projectId);

            // Authorization check
            project.EnsureCanBeModifiedBy(userId, userRole);

            // Delete project
            await _unitOfWork.Projects.DeleteAsync(project, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
