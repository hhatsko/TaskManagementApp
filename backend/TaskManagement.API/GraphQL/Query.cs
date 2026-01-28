using HotChocolate.Data;
using TaskManagement.Infrastructure.Models;
using TaskManagement.Domain.Entities;
using HotChocolate.Authorization;
using System.Security.Claims;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Mappings;

namespace TaskManagement.API.GraphQL;

public class Query
{
    /// <summary>
    /// Get all users (Admin only)
    /// </summary>
    [Authorize]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<User> GetUsers(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal)
    {
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
        if (userRole != "Admin")
            throw new GraphQLException("Unauthorized - Admin only");

        return context.Users;
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [UseProjection]
    public User? GetUser([Service] TaskManagementDbContext context, int id)
        => context.Users.FirstOrDefault(u => u.Id == id);

    /// <summary>
    /// Get current user profile
    /// </summary>
    [Authorize]
    public async Task<UserResponseDto?> Me(
        [Service] IAuthService authService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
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
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        return await projectService.GetUserProjectsAsync(userId);
    }

    /// <summary>
    /// Get all tasks for a specific project
    /// </summary>
    [Authorize]
    public async Task<IEnumerable<TaskResponseDto>> ProjectTasks(
        int projectId,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        return await taskService.GetTasksByProjectIdAsync(projectId, userId, userRole);
    }

    /// <summary>
    /// Get project by ID (only if user owns it or is admin)
    /// </summary>
    [Authorize]
    public async Task<ProjectResponseDto?> GetProject(
        int id,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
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
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        if (projectId.HasValue)
        {
            return await taskService.GetTasksByProjectIdAsync(projectId.Value, userId, userRole);
        }

        // For now, return empty if no projectId (we don't have GetAllTasks yet)
        return new List<TaskResponseDto>();
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    [Authorize]
    public async Task<TaskResponseDto?> GetTask(
        int id,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        return await taskService.GetTaskByIdAsync(id, userId, userRole);
    }

    /// <summary>
    /// Get all comments for a specific task
    /// </summary>
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Comment> GetComments([Service] TaskManagementDbContext context, int? taskId = null)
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
        int? entityId = null)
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
