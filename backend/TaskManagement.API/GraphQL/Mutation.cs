using TaskManagement.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BCrypt.Net;

namespace TaskManagement.API.GraphQL;

public class Mutation
{
    /// <summary>
    /// Login user and return JWT token
    /// </summary>
    public async Task<AuthPayload> Login(
        string email,
        string password,
        [Service] TaskManagementDbContext context,
        [Service] TokenService tokenService)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);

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

        return new AuthPayload
        {
            Token = token,
            User = user
        };
    }

    /// <summary>
    /// Register new user and return JWT token
    /// </summary>
    public async Task<AuthPayload> Register(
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
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
        {
            throw new GraphQLException("User with this email already exists");
        }

        // Create new user
        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password), // Hash password with BCrypt
            FirstName = firstName,
            LastName = lastName,
            Role = "User", // Default role
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var token = tokenService.GenerateToken(user);

        return new AuthPayload
        {
            Token = token,
            User = user
        };
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [Authorize]
    public async Task<Project> CreateProject(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        string name,
        string? description)
    {
        // Validate inputs
        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new GraphQLException("Project name must be between 1 and 200 characters");

        if (description != null && description.Length > 2000)
            throw new GraphQLException("Project description cannot exceed 2000 characters");

        // Trim inputs
        name = name.Trim();
        description = description?.Trim();

        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var project = new Project
        {
            Name = name,
            Description = description,
            OwnerId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        // Log activity
        await LogActivity(context, "Project", project.Id, "Created", userId,
            $"{{\"Name\":\"{name}\",\"Description\":\"{description}\"}}");

        return project;
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    [Authorize]
    public async Task<Project> UpdateProject(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int id,
        string? name,
        string? description)
    {
        // Validate inputs
        if (name != null && (string.IsNullOrWhiteSpace(name) || name.Length > 200))
            throw new GraphQLException("Project name must be between 1 and 200 characters");

        if (description != null && description.Length > 2000)
            throw new GraphQLException("Project description cannot exceed 2000 characters");

        // Trim inputs
        name = name?.Trim();
        description = description?.Trim();

        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var project = await context.Projects.FindAsync(id)
            ?? throw new Exception($"Project with ID {id} not found");

        // Only owner or admin can update
        if (project.OwnerId != userId && userRole != "Admin")
        {
            throw new GraphQLException("You don't have permission to update this project");
        }

        if (name != null) project.Name = name;
        if (description != null) project.Description = description;
        project.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        await LogActivity(context, "Project", id, "Updated", project.OwnerId,
            $"{{\"Name\":\"{name}\",\"Description\":\"{description}\"}}");

        return project;
    }

    /// <summary>
    /// Delete a project
    /// </summary>
    [Authorize]
    public async Task<bool> DeleteProject(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int id)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var project = await context.Projects.FindAsync(id);
        if (project == null) return false;

        // Only owner or admin can delete
        if (project.OwnerId != userId && userRole != "Admin")
        {
            throw new GraphQLException("You don't have permission to delete this project");
        }

        await LogActivity(context, "Project", id, "Deleted", project.OwnerId,
            $"{{\"Name\":\"{project.Name}\"}}");

        context.Projects.Remove(project);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [Authorize]
    public async Task<Infrastructure.Models.Task> CreateTask(
        [Service] TaskManagementDbContext context,
        string title,
        string? description,
        int projectId,
        string status = "Todo",
        string priority = "Medium",
        int? assignedToId = null,
        DateTime? dueDate = null)
    {
        // Validate inputs
        if (string.IsNullOrWhiteSpace(title) || title.Length > 255)
            throw new GraphQLException("Task title must be between 1 and 255 characters");

        if (description != null && description.Length > 4000)
            throw new GraphQLException("Task description cannot exceed 4000 characters");

        // Trim inputs
        title = title.Trim();
        description = description?.Trim();

        var task = new Infrastructure.Models.Task
        {
            Title = title,
            Description = description,
            ProjectId = projectId,
            Status = status,
            Priority = priority,
            AssignedToId = assignedToId,
            DueDate = dueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        var project = await context.Projects.FindAsync(projectId);
        await LogActivity(context, "Task", task.Id, "Created", project?.OwnerId ?? 0,
            $"{{\"Title\":\"{title}\",\"Status\":\"{status}\",\"Priority\":\"{priority}\"}}");

        return task;
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [Authorize]
    public async Task<Infrastructure.Models.Task> UpdateTask(
        [Service] TaskManagementDbContext context,
        int id,
        string? title,
        string? description,
        string? status,
        string? priority,
        int? assignedToId,
        DateTime? dueDate)
    {
        // Validate inputs
        if (title != null && (string.IsNullOrWhiteSpace(title) || title.Length > 255))
            throw new GraphQLException("Task title must be between 1 and 255 characters");

        if (description != null && description.Length > 4000)
            throw new GraphQLException("Task description cannot exceed 4000 characters");

        // Trim inputs
        title = title?.Trim();
        description = description?.Trim();

        var task = await context.Tasks.FindAsync(id)
            ?? throw new Exception($"Task with ID {id} not found");

        var oldStatus = task.Status;
        var changes = new List<string>();

        if (title != null && title != task.Title)
        {
            changes.Add($"\"Title\":\"{title}\"");
            task.Title = title;
        }
        if (description != null) task.Description = description;
        if (status != null && status != task.Status)
        {
            changes.Add($"\"OldStatus\":\"{oldStatus}\",\"NewStatus\":\"{status}\"");
            task.Status = status;
        }
        if (priority != null) task.Priority = priority;
        if (assignedToId.HasValue) task.AssignedToId = assignedToId.Value;
        if (dueDate.HasValue) task.DueDate = dueDate.Value;

        task.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        var project = await context.Projects.FindAsync(task.ProjectId);
        var action = oldStatus != task.Status ? "StatusChanged" : "Updated";
        await LogActivity(context, "Task", id, action, project?.OwnerId ?? 0,
            $"{{{string.Join(",", changes)}}}");

        return task;
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [Authorize]
    public async Task<bool> DeleteTask([Service] TaskManagementDbContext context, int id)
    {
        var task = await context.Tasks.FindAsync(id);
        if (task == null) return false;

        var project = await context.Projects.FindAsync(task.ProjectId);
        await LogActivity(context, "Task", id, "Deleted", project?.OwnerId ?? 0,
            $"{{\"Title\":\"{task.Title}\"}}");

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Add a comment to a task
    /// </summary>
    [Authorize]
    public async Task<Comment> AddComment(
        [Service] TaskManagementDbContext context,
        int taskId,
        int userId,
        string content)
    {
        var comment = new Comment
        {
            TaskId = taskId,
            UserId = userId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        context.Comments.Add(comment);
        await context.SaveChangesAsync();

        await LogActivity(context, "Comment", comment.Id, "Created", userId,
            $"{{\"Content\":\"{content.Substring(0, Math.Min(50, content.Length))}...\"}}");

        return comment;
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

public class AuthPayload
{
    public string Token { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}
