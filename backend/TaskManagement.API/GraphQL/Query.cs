using HotChocolate.Data;
using TaskManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskManagement.API.GraphQL;

public class Query
{
    /// <summary>
    /// Get all users (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<User> GetUsers([Service] TaskManagementDbContext context)
        => context.Users;

    /// <summary>
    /// Get user by ID
    /// </summary>
    [UseProjection]
    public User? GetUser([Service] TaskManagementDbContext context, int id)
        => context.Users.FirstOrDefault(u => u.Id == id);

    /// <summary>
    /// Get all projects (filtered by owner for regular users, admins see all)
    /// </summary>
    [Authorize]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Project> GetProjects(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Admins see all projects, regular users see only their own
        if (userRole == "Admin")
        {
            return context.Projects;
        }

        return context.Projects.Where(p => p.OwnerId == userId);
    }

    /// <summary>
    /// Get project by ID (only if user owns it or is admin)
    /// </summary>
    [Authorize]
    [UseProjection]
    public Project? GetProject(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int id)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var project = context.Projects.FirstOrDefault(p => p.Id == id);

        if (project == null) return null;

        // Only owner or admin can view
        if (project.OwnerId != userId && userRole != "Admin")
        {
            return null;
        }

        return project;
    }

    /// <summary>
    /// Get all tasks (filtered by user's projects for regular users, admins see all)
    /// </summary>
    [Authorize]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Infrastructure.Models.Task> GetTasks(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int? projectId = null)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var query = context.Tasks.AsQueryable();

        if (projectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == projectId.Value);
        }

        // Regular users only see tasks from their own projects or assigned to them
        if (userRole != "Admin")
        {
            query = query.Where(t =>
                context.Projects.Any(p => p.Id == t.ProjectId && p.OwnerId == userId) ||
                t.AssignedToId == userId
            );
        }

        // Order by Status, then by Priority, then by CreatedAt
        return query.OrderBy(t => t.Status).ThenBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    [UseProjection]
    public Infrastructure.Models.Task? GetTask([Service] TaskManagementDbContext context, int id)
        => context.Tasks.FirstOrDefault(t => t.Id == id);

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
    [Authorize(Roles = "Admin")]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<ActivityLog> GetActivityLogs(
        [Service] TaskManagementDbContext context,
        string? entityType = null,
        int? entityId = null)
    {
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
