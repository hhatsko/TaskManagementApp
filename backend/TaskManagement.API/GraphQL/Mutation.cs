using TaskManagement.Infrastructure.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.API.Services;
using TaskManagement.API.GraphQL.Inputs;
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
        LoginInput input,
        [Service] IAuthService authService,
        [Service] TokenService tokenService,
        [Service] IValidator<LoginDto> validator)
    {
        var dto = new LoginDto(input.Email, input.Password);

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
        RegisterInput input,
        [Service] IAuthService authService,
        [Service] TokenService tokenService,
        [Service] IValidator<RegisterDto> validator)
    {
        var dto = new RegisterDto(input.Email, input.Password, input.FirstName, input.LastName);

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
        CreateProjectInput input,
        [Service] IProjectService projectService,
        [Service] IValidator<CreateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var dto = new CreateProjectDto(input.Name, input.Description);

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
        UpdateProjectInput input,
        [Service] IProjectService projectService,
        [Service] IValidator<UpdateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
        var dto = new UpdateProjectDto(input.Id, input.Name, input.Description);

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
        CreateTaskInput input,
        [Service] ITaskService taskService,
        [Service] IValidator<CreateTaskDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Map string priority to enum
        var priorityEnum = (input.Priority ?? "Medium") switch
        {
            "Low" => Priority.Low,
            "Medium" => Priority.Medium,
            "High" => Priority.High,
            "Critical" => Priority.Critical,
            _ => Priority.Medium
        };

        var dto = new CreateTaskDto(input.ProjectId, input.Title, input.Description, priorityEnum, input.DueDate);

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
        UpdateTaskInput input,
        [Service] ITaskService taskService,
        [Service] IValidator<UpdateTaskDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Map string priority to enum
        var priorityEnum = input.Priority switch
        {
            "Low" => Priority.Low,
            "Medium" => Priority.Medium,
            "High" => Priority.High,
            "Critical" => Priority.Critical,
            _ => Priority.Medium
        };

        var dto = new UpdateTaskDto(input.Id, input.Title, input.Description, priorityEnum, input.DueDate);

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
    /// Update task status with state transition validation
    /// </summary>
    [Authorize]
    public async Task<TaskResponseDto> UpdateTaskStatus(
        UpdateTaskStatusInput input,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Parse status enum
        if (!Enum.TryParse<Domain.ValueObjects.TaskStatus>(input.NewStatus, true, out var newStatus))
        {
            throw new GraphQLException($"Invalid status value: {input.NewStatus}. Valid values are: ToDo, InProgress, Done, Cancelled");
        }

        var task = await taskService.GetTaskByIdAsync(input.TaskId, userId, role);
        if (task == null)
        {
            throw new GraphQLException($"Task with ID {input.TaskId} not found or you don't have access to it.");
        }

        // Create UpdateTaskDto with new status
        var dto = new UpdateTaskDto(input.TaskId, task.Title, task.Description, (Priority)task.Priority, task.DueDate)
        {
            Status = newStatus
        };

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
