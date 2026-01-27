# Task 1.4: Implement Application Service Layer

**Priority:** P0 (Critical - Blocking)  
**Estimated Time:** 5 hours  
**Dependencies:** Tasks 1.1 (Domain), 1.2 (Repositories), 1.3 (Unit of Work) ✅ All Complete  
**Blocks:** Task 1.5 (Validation)

---

## Context

### Current State

- Domain layer with rich entities ✅
- Repository Pattern implemented ✅
- Unit of Work Pattern implemented ✅
- GraphQL mutations contain ALL business logic (PROBLEM)
- GraphQL mutations inject DbContext directly (PROBLEM)
- No service layer (violates Clean Architecture)

### Problem

**Current Architecture (WRONG):**

```
GraphQL Mutation (Presentation Layer)
    ↓ contains business logic
    ↓ injects DbContext directly
    ↓ performs validation
    ↓ saves to database
    ❌ Violates Single Responsibility
    ❌ Violates Separation of Concerns
    ❌ Cannot unit test business logic
    ❌ Cannot reuse logic outside GraphQL
```

**Example of Current Problem:**

```csharp
// GraphQL/Mutation.cs - EVERYTHING in one place!
public class Mutation
{
    public async Task<Project> CreateProject(
        string name,
        string? description,
        TaskManagementDbContext context, // Direct DbContext! ❌
        ClaimsPrincipal claimsPrincipal)
    {
        // Validation logic ❌
        if (string.IsNullOrEmpty(name))
            throw new GraphQLException("Name required");

        // Business logic ❌
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var project = new Project { Name = name, OwnerId = userId };

        // Data access ❌
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        return project;
    }
}
```

### Goal

Implement **Application Service Layer** to:

- Extract business logic from GraphQL mutations
- Use Unit of Work for coordinated saves
- Use repositories for data access
- Enable unit testing of business logic
- Follow Clean Architecture layering
- Single Responsibility: Services handle business logic, GraphQL handles HTTP/presentation

### Reference

- Review: `docs/review/02_ARCHITECTURE_REVIEW.md` (Section: "Missing Service Layer")
- Improvement Plan: `docs/review/03_IMPROVEMENT_PLAN.md` (Task 1.4)

---

## What to Create

### Architecture Overview

```
Presentation Layer (GraphQL Mutations)
    ↓ depends on
Application Layer (Services) ← NEW!
    ↓ depends on
Domain Layer (Interfaces: IUnitOfWork, IRepository)
    ↑ implemented by
Infrastructure Layer (UnitOfWork, Repositories, DbContext)
```

**Key Principle:** Services contain business logic, GraphQL is thin presentation layer.

---

## Implementation Plan

### Step 1: Create Application Project

Create new project `TaskManagement.Application` between API and Domain layers.

---

#### Terminal Command: Create Project

```powershell
cd C:\ze_courses\TaskManagementApp\backend
dotnet new classlib -n TaskManagement.Application -f net10.0
dotnet sln add TaskManagement.Application
```

#### Terminal Command: Add Project References

```powershell
cd TaskManagement.Application
dotnet add reference ../TaskManagement.Domain
```

#### Terminal Command: Update API Project Reference

```powershell
cd ../TaskManagement.API
dotnet add reference ../TaskManagement.Application
```

#### Delete Default File

Delete `TaskManagement.Application/Class1.cs` (not needed)

---

### Step 2: Create DTOs (Data Transfer Objects)

Create DTOs in `TaskManagement.Application/DTOs/` for input/output.

---

#### File: `Application/DTOs/CreateProjectDto.cs`

**Purpose:** Input data for creating a project

```csharp
namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for creating a new project.
/// </summary>
public record CreateProjectDto(
    string Name,
    string? Description
);
```

---

#### File: `Application/DTOs/UpdateProjectDto.cs`

**Purpose:** Input data for updating a project

```csharp
namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for updating an existing project.
/// </summary>
public record UpdateProjectDto(
    int Id,
    string Name,
    string? Description
);
```

---

#### File: `Application/DTOs/CreateTaskDto.cs`

**Purpose:** Input data for creating a task

```csharp
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for creating a new task.
/// </summary>
public record CreateTaskDto(
    int ProjectId,
    string Title,
    string? Description,
    Priority Priority,
    int? AssignedToId,
    DateTime? DueDate
);
```

---

#### File: `Application/DTOs/UpdateTaskDto.cs`

**Purpose:** Input data for updating a task

```csharp
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for updating an existing task.
/// </summary>
public record UpdateTaskDto(
    int Id,
    string Title,
    string? Description,
    Priority Priority,
    DateTime? DueDate
);
```

---

#### File: `Application/DTOs/UpdateTaskStatusDto.cs`

**Purpose:** Input data for changing task status

```csharp
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for updating task status.
/// </summary>
public record UpdateTaskStatusDto(
    int TaskId,
    TaskStatus NewStatus
);
```

---

#### File: `Application/DTOs/CreateCommentDto.cs`

**Purpose:** Input data for creating a comment

```csharp
namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for creating a new comment.
/// </summary>
public record CreateCommentDto(
    int TaskId,
    string Content
);
```

---

### Step 3: Create Service Interfaces

Create service interfaces in `TaskManagement.Application/Interfaces/`.

---

#### File: `Application/Interfaces/IProjectService.cs`

**Purpose:** Project business logic contract

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Service interface for project-related business logic.
/// </summary>
public interface IProjectService
{
    /// <summary>
    /// Gets all projects for a specific user.
    /// </summary>
    Task<IEnumerable<Project>> GetUserProjectsAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a project by ID with authorization check.
    /// </summary>
    Task<Project> GetProjectByIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new project.
    /// </summary>
    Task<Project> CreateProjectAsync(CreateProjectDto dto, int ownerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing project.
    /// </summary>
    Task<Project> UpdateProjectAsync(UpdateProjectDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a project.
    /// </summary>
    Task DeleteProjectAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);
}
```

---

#### File: `Application/Interfaces/ITaskService.cs`

**Purpose:** Task business logic contract

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Service interface for task-related business logic.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Gets all tasks for a specific project.
    /// </summary>
    Task<IEnumerable<Task>> GetProjectTasksAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task by ID with authorization check.
    /// </summary>
    Task<Task> GetTaskByIdAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new task.
    /// </summary>
    Task<Task> CreateTaskAsync(CreateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    Task<Task> UpdateTaskAsync(UpdateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates task status.
    /// </summary>
    Task<Task> UpdateTaskStatusAsync(UpdateTaskStatusDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assigns a task to a user.
    /// </summary>
    Task<Task> AssignTaskAsync(int taskId, int? assigneeId, int userId, string? userRole, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a task.
    /// </summary>
    Task DeleteTaskAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);
}
```

---

### Step 4: Create Service Implementations

Create service implementations in `TaskManagement.Application/Services/`.

---

#### File: `Application/Services/ProjectService.cs`

**Purpose:** Project business logic implementation

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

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

    public async Task<IEnumerable<Project>> GetUserProjectsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Projects.GetByOwnerIdAsync(userId, cancellationToken);
    }

    public async Task<Project> GetProjectByIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);

        if (project == null)
            throw new ProjectNotFoundException(projectId);

        // Authorization check
        project.EnsureCanBeModifiedBy(userId, userRole);

        return project;
    }

    public async Task<Project> CreateProjectAsync(CreateProjectDto dto, int ownerId, CancellationToken cancellationToken = default)
    {
        // Use domain factory method (validation inside)
        var project = Project.Create(ownerId, dto.Name, dto.Description);

        // Add to repository
        await _unitOfWork.Projects.AddAsync(project, cancellationToken);

        // Save changes (Unit of Work coordinates)
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project;
    }

    public async Task<Project> UpdateProjectAsync(UpdateProjectDto dto, int userId, string? userRole, CancellationToken cancellationToken = default)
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

        return project;
    }

    public async Task DeleteProjectAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default)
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
```

---

#### File: `Application/Services/TaskService.cs`

**Purpose:** Task business logic implementation

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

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

    public async Task<IEnumerable<Task>> GetProjectTasksAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        // Verify user has access to project
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);

        if (project == null)
            throw new ProjectNotFoundException(projectId);

        project.EnsureCanBeModifiedBy(userId, userRole);

        // Get tasks for project
        return await _unitOfWork.Tasks.GetByProjectIdAsync(projectId, cancellationToken);
    }

    public async Task<Task> GetTaskByIdAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);

        if (task == null)
            throw new TaskNotFoundException(taskId);

        // Verify user has access to project
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
        project?.EnsureCanBeModifiedBy(userId, userRole);

        return task;
    }

    public async Task<Task> CreateTaskAsync(CreateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        // Verify project exists and user has access
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId, cancellationToken);

        if (project == null)
            throw new ProjectNotFoundException(dto.ProjectId);

        project.EnsureCanBeModifiedBy(userId, userRole);

        // Use domain factory method (validation inside)
        var task = Task.Create(
            dto.ProjectId,
            dto.Title,
            dto.Description,
            dto.Priority,
            dto.AssignedToId,
            dto.DueDate);

        // Add to repository
        await _unitOfWork.Tasks.AddAsync(task, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<Task> UpdateTaskAsync(UpdateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(dto.Id, cancellationToken);

        if (task == null)
            throw new TaskNotFoundException(dto.Id);

        // Verify project access
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
        project?.EnsureCanBeModifiedBy(userId, userRole);

        // Update details (domain logic with validation)
        task.UpdateDetails(dto.Title, dto.Description, dto.Priority, dto.DueDate);

        // Mark as updated
        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<Task> UpdateTaskStatusAsync(UpdateTaskStatusDto dto, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId, cancellationToken);

        if (task == null)
            throw new TaskNotFoundException(dto.TaskId);

        // Verify project access
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
        project?.EnsureCanBeModifiedBy(userId, userRole);

        // Transition status (domain logic with workflow validation)
        task.TransitionTo(dto.NewStatus, userRole);

        // Mark as updated
        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<Task> AssignTaskAsync(int taskId, int? assigneeId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);

        if (task == null)
            throw new TaskNotFoundException(taskId);

        // Verify project access
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
        project?.EnsureCanBeModifiedBy(userId, userRole);

        // Assign task (domain logic)
        task.AssignTo(assigneeId);

        // Mark as updated
        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task DeleteTaskAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);

        if (task == null)
            throw new TaskNotFoundException(taskId);

        // Verify project access
        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId, cancellationToken);
        project?.EnsureCanBeModifiedBy(userId, userRole);

        // Delete task
        await _unitOfWork.Tasks.DeleteAsync(task, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
```

---

### Step 5: Register Services in DI Container

Update `Program.cs` in `TaskManagement.API` to register services.

---

#### File: `API/Program.cs` (Modification)

**Add using statement:**

```csharp
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services;
```

**Add service registrations after Unit of Work:**

```csharp
// Application Services (NEW)
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
```

**Full section should look like:**

```csharp
// Database
builder.Services.AddDbContext<TaskManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Repositories (backward compatibility)
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// Application Services (NEW)
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
```

---

### Step 6: Refactor GraphQL Mutations

Update GraphQL mutations to use services instead of DbContext.

---

#### File: `API/GraphQL/Mutation.cs` (MAJOR REFACTOR)

**Before (Bad - Business logic in GraphQL):**

```csharp
public async Task<Project> CreateProject(
    string name,
    string? description,
    TaskManagementDbContext context, // Direct DbContext ❌
    ClaimsPrincipal claimsPrincipal)
{
    // Validation, business logic, data access all mixed ❌
    if (string.IsNullOrEmpty(name))
        throw new GraphQLException("Project name is required");

    var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
    var project = new Project { Name = name, OwnerId = userId };

    context.Projects.Add(project);
    await context.SaveChangesAsync();

    return project;
}
```

**After (Good - Thin presentation layer):**

```csharp
public async Task<Project> CreateProject(
    string name,
    string? description,
    [Service] IProjectService projectService, // Service injection ✅
    ClaimsPrincipal claimsPrincipal)
{
    var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);

    var dto = new CreateProjectDto(name, description);

    // Service handles everything ✅
    return await projectService.CreateProjectAsync(dto, userId);
}
```

**Complete refactored Mutation.cs:**

```csharp
using HotChocolate;
using HotChocolate.Authorization;
using System.Security.Claims;
using TaskManagement.Domain.Entities;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.DTOs;

namespace TaskManagement.API.GraphQL;

public class Mutation
{
    // ===== PROJECT MUTATIONS =====

    [Authorize]
    public async Task<Project> CreateProject(
        string name,
        string? description,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var dto = new CreateProjectDto(name, description);

        return await projectService.CreateProjectAsync(dto, userId);
    }

    [Authorize]
    public async Task<Project> UpdateProject(
        int id,
        string name,
        string? description,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
        var dto = new UpdateProjectDto(id, name, description);

        return await projectService.UpdateProjectAsync(dto, userId, role);
    }

    [Authorize]
    public async Task<bool> DeleteProject(
        int id,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        await projectService.DeleteProjectAsync(id, userId, role);
        return true;
    }

    // ===== TASK MUTATIONS =====

    [Authorize]
    public async Task<Task> CreateTask(
        int projectId,
        string title,
        string? description,
        int priority,
        int? assignedToId,
        DateTime? dueDate,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var dto = new CreateTaskDto(
            projectId,
            title,
            description,
            (Domain.ValueObjects.Priority)priority,
            assignedToId,
            dueDate);

        return await taskService.CreateTaskAsync(dto, userId, role);
    }

    [Authorize]
    public async Task<Task> UpdateTask(
        int id,
        string title,
        string? description,
        int priority,
        DateTime? dueDate,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var dto = new UpdateTaskDto(
            id,
            title,
            description,
            (Domain.ValueObjects.Priority)priority,
            dueDate);

        return await taskService.UpdateTaskAsync(dto, userId, role);
    }

    [Authorize]
    public async Task<Task> UpdateTaskStatus(
        int taskId,
        int status,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var dto = new UpdateTaskStatusDto(
            taskId,
            (Domain.ValueObjects.TaskStatus)status);

        return await taskService.UpdateTaskStatusAsync(dto, userId, role);
    }

    [Authorize]
    public async Task<Task> AssignTask(
        int taskId,
        int? assignedToId,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value);

        return await taskService.AssignTaskAsync(taskId, assignedToId, userId, role);
    }

    [Authorize]
    public async Task<bool> DeleteTask(
        int id,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        await taskService.DeleteTaskAsync(id, userId, role);
        return true;
    }
}
```

---

### Step 7: Refactor GraphQL Query

Update Query.cs to use services.

---

#### File: `API/GraphQL/Query.cs` (REFACTOR)

```csharp
using HotChocolate;
using HotChocolate.Authorization;
using System.Security.Claims;
using TaskManagement.Domain.Entities;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.GraphQL;

public class Query
{
    [Authorize]
    public async Task<IEnumerable<Project>> GetProjects(
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);

        return await projectService.GetUserProjectsAsync(userId);
    }

    [Authorize]
    public async Task<Project> GetProject(
        int id,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        return await projectService.GetProjectByIdAsync(id, userId, role);
    }

    [Authorize]
    public async Task<IEnumerable<Task>> GetTasks(
        int projectId,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        return await taskService.GetProjectTasksAsync(projectId, userId, role);
    }

    [Authorize]
    public async Task<Task> GetTask(
        int id,
        [Service] ITaskService taskService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        return await taskService.GetTaskByIdAsync(id, userId, role);
    }
}
```

---

## Acceptance Criteria

### Must Have (All required for approval):

**Application Project Created:**

- [ ] `TaskManagement.Application` project created with .NET 10
- [ ] Added to solution file
- [ ] References `TaskManagement.Domain`
- [ ] Referenced by `TaskManagement.API`
- [ ] `Class1.cs` deleted

**DTOs Created (6 files):**

- [ ] `CreateProjectDto.cs` - name, description
- [ ] `UpdateProjectDto.cs` - id, name, description
- [ ] `CreateTaskDto.cs` - projectId, title, description, priority, assignedToId, dueDate
- [ ] `UpdateTaskDto.cs` - id, title, description, priority, dueDate
- [ ] `UpdateTaskStatusDto.cs` - taskId, newStatus
- [ ] `CreateCommentDto.cs` - taskId, content

**Service Interfaces Created (2 files):**

- [ ] `IProjectService.cs` - 5 methods (Get, GetById, Create, Update, Delete)
- [ ] `ITaskService.cs` - 7 methods (Get, GetById, Create, Update, UpdateStatus, Assign, Delete)

**Service Implementations Created (2 files):**

- [ ] `ProjectService.cs` - implements IProjectService, uses IUnitOfWork
- [ ] `TaskService.cs` - implements ITaskService, uses IUnitOfWork

**Dependency Injection:**

- [ ] Services registered in `Program.cs` with `AddScoped`
- [ ] Using statements added for Application layer

**GraphQL Refactoring:**

- [ ] `Mutation.cs` refactored to use services (no DbContext injection)
- [ ] `Query.cs` refactored to use services (no DbContext injection)
- [ ] All mutations use `[Service]` attribute for DI
- [ ] All business logic removed from GraphQL layer

**Code Quality:**

- [ ] DTOs use `record` types
- [ ] Services use domain factory methods (Project.Create, Task.Create)
- [ ] Services use domain business logic methods (UpdateDetails, TransitionTo)
- [ ] Services use Unit of Work for SaveChangesAsync
- [ ] Authorization checks use domain methods (EnsureCanBeModifiedBy)
- [ ] Exception handling uses domain exceptions (ProjectNotFoundException, etc.)

**Build & Compile:**

- [ ] Application project builds successfully
- [ ] API project builds successfully
- [ ] All projects build successfully
- [ ] Zero build errors or warnings

**Project Structure:**

- [ ] Application layer between API and Domain
- [ ] DTOs in Application/DTOs folder
- [ ] Interfaces in Application/Interfaces folder
- [ ] Services in Application/Services folder
- [ ] Proper layering: API → Application → Domain ← Infrastructure

**Git Commit:**

- [ ] Changes committed with message: "feat: implement application service layer (Task 1.4)"
- [ ] Commit includes new project + 10 new files + 2 refactored files

---

## Implementation Notes

### Important Guidelines:

1. **DTOs vs Domain Entities:**
   - DTOs = Data transfer (input/output)
   - Domain Entities = Business logic
   - Services convert DTOs → Domain Entities

2. **Services Use Domain Logic:**

   ```csharp
   // Use domain factory methods
   var project = Project.Create(ownerId, dto.Name, dto.Description);

   // Use domain business methods
   project.UpdateDetails(dto.Name, dto.Description);
   task.TransitionTo(dto.NewStatus, userRole);
   ```

3. **Services Use Unit of Work:**

   ```csharp
   await _unitOfWork.Projects.AddAsync(project);
   await _unitOfWork.SaveChangesAsync(); // Single save!
   ```

4. **GraphQL is Thin:**

   ```csharp
   // GraphQL only maps input → DTO → Service
   var dto = new CreateProjectDto(name, description);
   return await projectService.CreateProjectAsync(dto, userId);
   ```

5. **Authorization:**
   - Extract userId and role from ClaimsPrincipal
   - Pass to service methods
   - Service calls domain authorization methods

### Watch Out For:

- ⚠️ **Don't** put business logic in GraphQL mutations (thin layer!)
- ⚠️ **Don't** inject DbContext in GraphQL (use services!)
- ⚠️ **Don't** create domain entities in GraphQL (use DTOs!)
- ⚠️ **Don't** forget to register services in DI
- ⚠️ **Don't** forget to update project references
- ⚠️ **Don't** skip authorization checks in services

---

## Files Summary

### To Create:

**New Project:**

- `TaskManagement.Application` project

**DTOs (6 files):**

- `Application/DTOs/CreateProjectDto.cs`
- `Application/DTOs/UpdateProjectDto.cs`
- `Application/DTOs/CreateTaskDto.cs`
- `Application/DTOs/UpdateTaskDto.cs`
- `Application/DTOs/UpdateTaskStatusDto.cs`
- `Application/DTOs/CreateCommentDto.cs`

**Service Interfaces (2 files):**

- `Application/Interfaces/IProjectService.cs`
- `Application/Interfaces/ITaskService.cs`

**Service Implementations (2 files):**

- `Application/Services/ProjectService.cs`
- `Application/Services/TaskService.cs`

**Total New Files:** 10 + 1 project

### To Modify (3 files):

- `API/Program.cs` - Add service registrations
- `API/GraphQL/Mutation.cs` - Refactor to use services
- `API/GraphQL/Query.cs` - Refactor to use services

### To Delete:

- `Application/Class1.cs` (auto-generated, not needed)

---

## Time Estimate

**5 hours** broken down as:

- 0.5h creating Application project and setting up references
- 1h creating DTOs (6 files)
- 0.5h creating service interfaces (2 files)
- 2h creating service implementations (2 files with business logic)
- 0.5h updating Program.cs DI registration
- 0.5h refactoring GraphQL Mutation.cs and Query.cs
- 0.5h testing builds and creating review request

---

## Next Steps After Completion

1. **Build:** Run `dotnet build` in solution root
2. **Test:** Manually test one mutation (e.g., CreateProject)
3. **Review Request:** Create `docs/refactoring/tasks/review-1.4.md`
4. **Commit:** Git commit with proper message
5. **Notify:** Tell Architect "Task 1.4 implementation complete, ready for review"

---

## Migration Impact

**CRITICAL:** This task FINALLY uses all previous work!

**What Gets Used:**

- ✅ Domain entities (Task 1.1) - Services call factory methods and business logic
- ✅ Repositories (Task 1.2) - Services use repositories for data access
- ✅ Unit of Work (Task 1.3) - Services coordinate saves across repositories

**Architecture Transformation:**

```
BEFORE:
GraphQL → DbContext (everything in GraphQL)

AFTER:
GraphQL → Services → UnitOfWork → Repositories → DbContext
(Proper Clean Architecture!) ✅
```

**Impact:**

- Business logic extracted from GraphQL
- Can now unit test services (Phase 2)
- Can reuse services (e.g., in REST API, gRPC)
- Proper separation of concerns

---

**Ready to implement! 🚀**

**This is the MOST IMPORTANT task in Phase 1!**

Switch to **Developer Session** and use this specification to implement the service layer.
