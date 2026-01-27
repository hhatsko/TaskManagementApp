using TaskManagement.Infrastructure.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.API.Services;
using HotChocolate.Authorization;
using System.Security.Claims;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.ValueObjects;
using FluentValidation;

namespace TaskManagement.API.GraphQL;

public class Mutation
{
    /// <summary>
    /// Login user and return JWT token
    /// </summary>
    public async Task<AuthResponseDto> Login(
        string email,
        string password,
        [Service] IAuthService authService,
        [Service] TokenService tokenService,
        [Service] IValidator<LoginDto> validator)
    {
        var dto = new LoginDto(email, password);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        // Authenticate via service
        var user = await authService.LoginAsync(dto);

        // Generate token (infrastructure concern)
        var token = tokenService.GenerateToken(user);

        return new AuthResponseDto(token, user.ToResponseDto());
    }

    /// <summary>
    /// Register new user and return JWT token
    /// </summary>
    public async Task<AuthResponseDto> Register(
        string email,
        string password,
        string firstName,
        string lastName,
        [Service] IAuthService authService,
        [Service] TokenService tokenService,
        [Service] IValidator<RegisterDto> validator)
    {
        var dto = new RegisterDto(email, password, firstName, lastName);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        // Register via service
        var user = await authService.RegisterAsync(dto);

        // Generate token (infrastructure concern)
        var token = tokenService.GenerateToken(user);

        return new AuthResponseDto(token, user.ToResponseDto());
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [Authorize]
    public async Task<ProjectResponseDto> CreateProject(
        string name,
        string? description,
        [Service] IProjectService projectService,
        [Service] IValidator<CreateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var dto = new CreateProjectDto(name, description);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        return await projectService.CreateProjectAsync(dto, userId);
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    [Authorize]
    public async Task<ProjectResponseDto> UpdateProject(
        int id,
        string name,
        string? description,
        [Service] IProjectService projectService,
        [Service] IValidator<UpdateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
        var dto = new UpdateProjectDto(id, name, description);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        return await projectService.UpdateProjectAsync(dto, userId, role);
    }

    /// <summary>
    /// Delete a project
    /// </summary>
    [Authorize]
    public async Task<bool> DeleteProject(
        int id,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Validate ID
        if (id <= 0)
            throw new GraphQLException("Project ID must be greater than 0.");

        await projectService.DeleteProjectAsync(id, userId, role);
        return true;
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [Authorize]
    public async Task<TaskResponseDto> CreateTask(
        int projectId,
        string title,
        [Service] ITaskService taskService,
        [Service] IValidator<CreateTaskDto> validator,
        ClaimsPrincipal claimsPrincipal,
        string? description = null,
        string priority = "Medium",
        DateTime? dueDate = null)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Map string priority to enum
        var priorityEnum = priority switch
        {
            "Low" => Priority.Low,
            "Medium" => Priority.Medium,
            "High" => Priority.High,
            "Critical" => Priority.Critical,
            _ => Priority.Medium
        };

        var dto = new CreateTaskDto(projectId, title, description, priorityEnum, dueDate);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        return await taskService.CreateTaskAsync(dto, userId, role);
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [Authorize]
    public async Task<TaskResponseDto> UpdateTask(
        int id,
        string title,
        string? description,
        string priority,
        DateTime? dueDate,
        [Service] ITaskService taskService,
        [Service] IValidator<UpdateTaskDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Map string priority to enum
        var priorityEnum = priority switch
        {
            "Low" => Priority.Low,
            "Medium" => Priority.Medium,
            "High" => Priority.High,
            "Critical" => Priority.Critical,
            _ => Priority.Medium
        };

        var dto = new UpdateTaskDto(id, title, description, priorityEnum, dueDate);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        return await taskService.UpdateTaskAsync(dto, userId, role);
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [Authorize]
    public async Task<bool> DeleteTask(
        int id,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Validate ID
        if (id <= 0)
            throw new GraphQLException("Task ID must be greater than 0.");

        await taskService.DeleteTaskAsync(id, userId, role);
        return true;
    }

    /// <summary>
    /// Add a comment to a task
    /// </summary>
    [Authorize]
    public async Task<CommentResponseDto> AddComment(
        [Service] TaskManagementDbContext context,
        int taskId,
        int userId,
        string content)
    {
        // Use domain factory method to create comment
        var comment = Comment.Create(taskId, userId, content);

        context.Comments.Add(comment);
        await context.SaveChangesAsync();

        await LogActivity(context, "Comment", comment.Id, "Created", userId,
            $"{{\"Content\":\"{content.Substring(0, Math.Min(50, content.Length))}...\"}}");

        return new CommentResponseDto(comment.Id, comment.TaskId, comment.UserId, comment.Content, comment.CreatedAt);
    }

    /// <summary>
    /// Delete a comment
    /// </summary>
    [Authorize]
    public async Task<bool> DeleteComment([Service] TaskManagementDbContext context, int id)
    {
        var comment = await context.Comments.FindAsync(id);
        if (comment == null) return false;

        await LogActivity(context, "Comment", id, "Deleted", comment.UserId, "{}");

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Helper method to log activities
    /// </summary>
    private async System.Threading.Tasks.Task LogActivity(
        TaskManagementDbContext context,
        string entityType,
        int entityId,
        string action,
        int userId,
        string changes)
    {
        var log = new ActivityLog
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            UserId = userId,
            Changes = changes,
            CreatedAt = DateTime.UtcNow
        };

        context.ActivityLogs.Add(log);
        await context.SaveChangesAsync();
    }
}
