using TaskManagement.Infrastructure.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Services;
using HotChocolate.Authorization;
using System.Security.Claims;
using BCrypt.Net;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Mappings;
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
        [Service] TaskManagementDbContext context,
        [Service] TokenService tokenService)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email.Value == email.ToLower());

        if (user == null)
        {
            throw new GraphQLException("Invalid email or password");
        }

        // Verify password using BCrypt
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new GraphQLException("Invalid email or password");
        }

        var token = tokenService.GenerateToken(user);

        return new AuthResponseDto(
            token,
            new UserResponseDto(user.Id, user.Email.Value, user.FirstName, user.LastName, user.Role, user.CreatedAt)
        );
    }

    /// <summary>
    /// Register new user and return JWT token
    /// </summary>
    public async Task<AuthResponseDto> Register(
        string email,
        string password,
        string firstName,
        string lastName,
        [Service] TaskManagementDbContext context,
        [Service] TokenService tokenService)
    {
        // Validate inputs
        if (string.IsNullOrWhiteSpace(email) || email.Length > 255)
            throw new GraphQLException("Email must be between 1 and 255 characters");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 128)
            throw new GraphQLException("Password must be between 8 and 128 characters");

        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 100)
            throw new GraphQLException("First name must be between 1 and 100 characters");

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 100)
            throw new GraphQLException("Last name must be between 1 and 100 characters");

        // Trim inputs
        email = email.Trim();
        firstName = firstName.Trim();
        lastName = lastName.Trim();

        // Check if user already exists
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email.Value == email.ToLower());
        if (existingUser != null)
        {
            throw new GraphQLException("User with this email already exists");
        }

        // Use domain factory method to create user
        var user = User.Create(
            email,
            BCrypt.Net.BCrypt.HashPassword(password),
            firstName,
            lastName);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var token = tokenService.GenerateToken(user);

        return new AuthResponseDto(
            token,
            new UserResponseDto(user.Id, user.Email.Value, user.FirstName, user.LastName, user.Role, user.CreatedAt)
        );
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
