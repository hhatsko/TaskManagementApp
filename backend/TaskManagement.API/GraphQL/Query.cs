using System.Security.Claims;
using HotChocolate.Authorization;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.API.GraphQL
{
    public class Query
    {
        /// <summary>
        /// Get all users (Admin only)
        /// </summary>
        [Authorize]
        public async Task<IEnumerable<UserResponseDto>> GetUsers(
            [Service] IAuthService authService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != "Admin")
                throw new GraphQLException("Unauthorized - Admin only");

            return await authService.GetAllUsersAsync();
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public async Task<UserResponseDto?> GetUser([Service] IAuthService authService, int id)
        {
            var user = await authService.GetUserByIdAsync(id);
            return user?.ToResponseDto();
        }

        /// <summary>
        /// Get current user profile
        /// </summary>
        [Authorize]
        public async Task<UserResponseDto?> Me(
            [Service] IAuthService authService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userId = int.Parse(
                claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
            var user = await authService.GetUserByIdAsync(userId);

            if (user == null)
                return null;

            return user.ToResponseDto();
        }

        /// <summary>
        /// Get all projects (filtered by owner for regular users, admins see all)
        /// </summary>
        [Authorize]
        public async Task<IEnumerable<ProjectResponseDto>> GetProjects(
            [Service] IProjectService projectService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userId = int.Parse(
                claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

            // Admins see all projects, regular users see only their own
            if (userRole == "Admin")
                return await projectService.GetAllProjectsAsync();

            return await projectService.GetUserProjectsAsync(userId);
        }

        /// <summary>
        /// Get project by ID (only if user owns it or is admin)
        /// </summary>
        [Authorize]
        public async Task<ProjectResponseDto?> GetProject(
            int id,
            [Service] IProjectService projectService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userId = int.Parse(
                claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

            return await projectService.GetProjectByIdAsync(id, userId, userRole);
        }

        /// <summary>
        /// Get all tasks (filtered by user's projects for regular users, admins see all)
        /// </summary>
        [Authorize]
        public async Task<IEnumerable<TaskResponseDto>> GetTasks(
            int? projectId,
            [Service] ITaskService taskService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userId = int.Parse(
                claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

            if (projectId.HasValue)
            {
                return await taskService.GetTasksByProjectIdAsync(
                    projectId.Value,
                    userId,
                    userRole
                );
            }

            // Admins see all tasks, regular users see their assigned tasks
            if (userRole == "Admin")
                return await taskService.GetAllTasksAsync();

            return await taskService.GetTasksByUserIdAsync(userId);
        }

        /// <summary>
        /// Get task by ID
        /// </summary>
        [Authorize]
        public async Task<TaskResponseDto?> GetTask(
            int id,
            [Service] ITaskService taskService,
            ClaimsPrincipal claimsPrincipal
        )
        {
            var userId = int.Parse(
                claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

            return await taskService.GetTaskByIdAsync(id, userId, userRole);
        }

        /// <summary>
        /// Get all comments for a specific task
        /// </summary>
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Comment> GetComments(
            [Service] TaskManagementDbContext context,
            int? taskId = null
        )
        {
            var query = context.Comments.AsQueryable();

            if (taskId.HasValue)
            {
                query = query.Where(c => c.TaskId == taskId.Value);
            }

            return query;
        }

        /// <summary>
        /// Get activity logs with optional filtering (Admin only)
        /// </summary>
        [Authorize]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<ActivityLog> GetActivityLogs(
            [Service] TaskManagementDbContext context,
            ClaimsPrincipal claimsPrincipal,
            string? entityType = null,
            int? entityId = null
        )
        {
            var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != "Admin")
                throw new GraphQLException("Unauthorized - Admin only");

            var query = context.ActivityLogs.AsQueryable();

            if (!string.IsNullOrEmpty(entityType))
            {
                query = query.Where(a => a.EntityType == entityType);
            }

            if (entityId.HasValue)
            {
                query = query.Where(a => a.EntityId == entityId.Value);
            }

            return query.OrderByDescending(a => a.CreatedAt);
        }
    }
}
