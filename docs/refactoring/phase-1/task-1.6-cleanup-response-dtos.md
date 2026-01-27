# Task 1.6: Code Cleanup and Response DTOs

**Priority:** P0 (Critical - Completes Phase 1)  
**Estimated Time:** 3 hours  
**Dependencies:** Tasks 1.1-1.5 ✅  
**Completes:** Phase 1 - Final cleanup to 9.5/10

---

## Context

### Current State

Phase 1 (Tasks 1.1-1.5) successfully implemented Clean Architecture but left 3 cleanup issues:

1. ⚠️ **Unused using statements** - Code noise
2. ⚠️ **Dual entity models** - Old Infrastructure/Models + new Domain/Entities coexist
3. ⚠️ **Domain exposure** - GraphQL returns domain entities instead of DTOs

### Problem

**Issue #1: Unused Usings**

```csharp
using Microsoft.EntityFrameworkCore;  // May not be used
using System.Linq;  // May not be used
```

**Issue #2: Dual Entity Models (CRITICAL)**

Currently have TWO versions of same entities:

- ✅ `Domain/Entities/User.cs` (rich, with business logic)
- ❌ `Infrastructure/Models/User.cs` (anemic, EF scaffolded) ← **REMOVE**
- ✅ `Domain/Entities/Project.cs` (rich)
- ❌ `Infrastructure/Models/Project.cs` (anemic) ← **REMOVE**
- ✅ `Domain/Entities/Task.cs` (rich)
- ❌ `Infrastructure/Models/Task.cs` (anemic) ← **REMOVE**
- ✅ `Domain/Entities/Comment.cs` (rich)
- ❌ `Infrastructure/Models/Comment.cs` (anemic) ← **REMOVE**
- ✅ `Infrastructure/Models/ActivityLog.cs` ← **KEEP** (no domain equivalent)

Still using old models in:

- Login/Register mutations (Infrastructure.Models.User)
- Comment mutations (Infrastructure.Models.Comment)
- All queries (Infrastructure.Models.\*)

**Issue #3: Domain Exposure**

```csharp
// Current (coupling API to domain)
public async Task<DomainProject> CreateProject(...) // ❌

// Should be (API contract independent)
public async Task<ProjectResponseDto> CreateProject(...) // ✅
```

### Goal

1. Remove unused usings (code cleanup)
2. Remove dual entities (eliminate confusion)
3. Add Response DTOs (decouple API from domain)
4. Achieve **9.5/10** architecture grade

---

## Implementation Plan

### Step 1: Run Code Formatter

Clean up code style issues (NOT unused usings - see note below).

---

#### Terminal Command: Format Code

```powershell
cd C:\ze_courses\TaskManagementApp\backend
dotnet format --verbosity diagnostic
```

**IMPORTANT NOTE:** `dotnet format` by default only fixes **whitespace and code style** issues. It does **NOT** remove unused usings unless you configure analyzers.

**What it WILL do:**

- Fix indentation
- Fix spacing
- Apply code style rules
- Modernize syntax (e.g., `content.Substring()` → `content[..]`)

**What it WON'T do:**

- Remove unused usings (requires IDE or manual removal)

**Unused Usings:** Currently, all using statements in Mutation.cs are actually **USED** because Login/Register have BCrypt and DbContext logic directly in the presentation layer. Once you implement AuthService (Step 3), those usings will become unused and can be removed manually or via IDE (Ctrl+. → "Remove Unnecessary Usings" in VS Code).

---

### Step 2: Create Response DTOs

Create Response DTOs in `TaskManagement.Application/DTOs/Responses/` for all outputs.

---

#### File: `Application/DTOs/Responses/UserResponseDto.cs`

```csharp
namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for User entity.
/// </summary>
public record UserResponseDto(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    DateTime CreatedAt
);
```

---

#### File: `Application/DTOs/Responses/ProjectResponseDto.cs`

```csharp
namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for Project entity.
/// </summary>
public record ProjectResponseDto(
    int Id,
    string Name,
    string? Description,
    int OwnerId,
    DateTime CreatedAt
);
```

---

#### File: `Application/DTOs/Responses/TaskResponseDto.cs`

```csharp
namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for Task entity.
/// </summary>
public record TaskResponseDto(
    int Id,
    int ProjectId,
    string Title,
    string? Description,
    int Status,
    int Priority,
    int? AssignedToId,
    DateTime? DueDate,
    DateTime CreatedAt
);
```

---

#### File: `Application/DTOs/Responses/CommentResponseDto.cs`

```csharp
namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for Comment entity.
/// </summary>
public record CommentResponseDto(
    int Id,
    int TaskId,
    int UserId,
    string Content,
    DateTime CreatedAt
);
```

---

#### File: `Application/DTOs/Responses/AuthResponseDto.cs`

```csharp
namespace TaskManagement.Application.DTOs.Responses;

/// <summary>
/// Response DTO for authentication (login/register).
/// </summary>
public record AuthResponseDto(
    string Token,
    UserResponseDto User
);
```

---

### Step 3: Create Mapping Extensions

Create extension methods to map Domain entities → Response DTOs.

---

#### File: `Application/Mappings/EntityMappingExtensions.cs`

```csharp
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

/// <summary>
/// Extension methods for mapping domain entities to response DTOs.
/// </summary>
public static class EntityMappingExtensions
{
    public static UserResponseDto ToResponseDto(this User user)
    {
        return new UserResponseDto(
            user.Id,
            user.Email.Value,
            user.FirstName,
            user.LastName,
            user.Role,
            user.CreatedAt
        );
    }

    public static ProjectResponseDto ToResponseDto(this Project project)
    {
        return new ProjectResponseDto(
            project.Id,
            project.Name,
            project.Description,
            project.OwnerId,
            project.CreatedAt
        );
    }

    public static TaskResponseDto ToResponseDto(this Domain.Entities.Task task)
    {
        return new TaskResponseDto(
            task.Id,
            task.ProjectId,
            task.Title,
            task.Description,
            (int)task.Status,
            (int)task.Priority,
            task.AssignedToId,
            task.DueDate,
            task.CreatedAt
        );
    }

    public static CommentResponseDto ToResponseDto(this Comment comment)
    {
        return new CommentResponseDto(
            comment.Id,
            comment.TaskId,
            comment.UserId,
            comment.Content,
            comment.CreatedAt
        );
    }
}
```

---

### Step 4: Update Service Interfaces to Return DTOs

Modify service interfaces to return Response DTOs instead of domain entities.

---

#### File: `Application/Interfaces/IProjectService.cs` (MODIFY)

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Service interface for project-related business logic.
/// </summary>
public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetUserProjectsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto> GetProjectByIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, int ownerId, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto> UpdateProjectAsync(UpdateProjectDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task DeleteProjectAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);
}
```

---

#### File: `Application/Interfaces/ITaskService.cs` (MODIFY)

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Service interface for task-related business logic.
/// </summary>
public interface ITaskService
{
    Task<IEnumerable<TaskResponseDto>> GetTasksByProjectIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> GetTaskByIdAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> UpdateTaskAsync(UpdateTaskDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> UpdateTaskStatusAsync(UpdateTaskStatusDto dto, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> AssignTaskAsync(int taskId, int? assigneeId, int userId, string? userRole, CancellationToken cancellationToken = default);
    Task DeleteTaskAsync(int taskId, int userId, string? userRole, CancellationToken cancellationToken = default);
}
```

---

### Step 5: Update Service Implementations

Update services to map domain entities to DTOs before returning.

---

#### File: `Application/Services/ProjectService.cs` (MODIFY)

Add mapping in all methods:

```csharp
using TaskManagement.Application.DTOs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;  // ← ADD
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetUserProjectsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetByOwnerIdAsync(userId, cancellationToken);
        return projects.Select(p => p.ToResponseDto());  // ← MAP TO DTO
    }

    public async Task<ProjectResponseDto> GetProjectByIdAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);
        if (project == null)
            throw new ProjectNotFoundException(projectId);

        project.EnsureCanBeModifiedBy(userId, userRole);
        return project.ToResponseDto();  // ← MAP TO DTO
    }

    public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, int ownerId, CancellationToken cancellationToken = default)
    {
        var project = Project.Create(ownerId, dto.Name, dto.Description);
        await _unitOfWork.Projects.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return project.ToResponseDto();  // ← MAP TO DTO
    }

    public async Task<ProjectResponseDto> UpdateProjectAsync(UpdateProjectDto dto, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.Id, cancellationToken);
        if (project == null)
            throw new ProjectNotFoundException(dto.Id);

        project.EnsureCanBeModifiedBy(userId, userRole);
        project.UpdateDetails(dto.Name, dto.Description);
        await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return project.ToResponseDto();  // ← MAP TO DTO
    }

    public async Task DeleteProjectAsync(int projectId, int userId, string? userRole, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);
        if (project == null)
            throw new ProjectNotFoundException(projectId);

        project.EnsureCanBeModifiedBy(userId, userRole);
        await _unitOfWork.Projects.DeleteAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
```

Apply same pattern to `TaskService.cs`.

---

### Step 6: Update GraphQL Mutations

Update mutations to return Response DTOs.

---

#### File: `API/GraphQL/Mutation.cs` (MODIFY)

```csharp
using TaskManagement.Application.DTOs.Responses;  // ← ADD
using TaskManagement.Application.Mappings;        // ← ADD

// Change return types from domain entities to DTOs
public async Task<ProjectResponseDto> CreateProject(...)  // ← CHANGED
public async Task<ProjectResponseDto> UpdateProject(...) // ← CHANGED
public async Task<TaskResponseDto> CreateTask(...)       // ← CHANGED
public async Task<TaskResponseDto> UpdateTask(...)       // ← CHANGED

// No changes to service calls - services now return DTOs!
```

---

### Step 7: Remove Old Infrastructure/Models Entities

Delete old EF-scaffolded entities (except ActivityLog).

---

#### Files to DELETE:

- ❌ `Infrastructure/Models/User.cs`
- ❌ `Infrastructure/Models/Project.cs`
- ❌ `Infrastructure/Models/Task.cs`
- ❌ `Infrastructure/Models/Comment.cs`
- ✅ **KEEP** `Infrastructure/Models/ActivityLog.cs`
- ✅ **KEEP** `Infrastructure/Models/TaskManagementDbContext.cs`

---

### Step 8: Update DbContext Mappings

Update DbContext to map to Domain entities instead of Infrastructure.Models.

---

#### File: `Infrastructure/Models/TaskManagementDbContext.cs` (MODIFY)

**Add using for domain entities:**

```csharp
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;
```

**Update DbSet mappings:**

```csharp
public virtual DbSet<User> Users { get; set; }           // ← Now maps to Domain.Entities.User
public virtual DbSet<Project> Projects { get; set; }     // ← Now maps to Domain.Entities.Project
public virtual DbSet<Task> Tasks { get; set; }           // ← Now maps to Domain.Entities.Task
public virtual DbSet<Comment> Comments { get; set; }     // ← Now maps to Domain.Entities.Comment
public virtual DbSet<ActivityLog> ActivityLogs { get; set; }  // ← Still Infrastructure.Models.ActivityLog
```

**Update OnModelCreating to configure domain entities:**

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // User entity configuration
    modelBuilder.Entity<User>(entity =>
    {
        entity.ToTable("Users");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedOnAdd();

        // Map Email value object
        entity.OwnsOne(e => e.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(255)
                .IsRequired();
        });

        entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
        entity.Property(e => e.Role).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedAt).IsRequired();

        entity.HasIndex(e => e.Email.Value).IsUnique();
    });

    // Project entity configuration
    modelBuilder.Entity<Project>(entity =>
    {
        entity.ToTable("Projects");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedOnAdd();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.Property(e => e.OwnerId).IsRequired();
        entity.Property(e => e.CreatedAt).IsRequired();
    });

    // Task entity configuration
    modelBuilder.Entity<Task>(entity =>
    {
        entity.ToTable("Tasks");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedOnAdd();
        entity.Property(e => e.ProjectId).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(2000);

        // Map enums as integers
        entity.Property(e => e.Status).HasConversion<int>().IsRequired();
        entity.Property(e => e.Priority).HasConversion<int>().IsRequired();

        entity.Property(e => e.DueDate);
        entity.Property(e => e.AssignedToId);
        entity.Property(e => e.CreatedAt).IsRequired();
    });

    // Comment entity configuration
    modelBuilder.Entity<Comment>(entity =>
    {
        entity.ToTable("Comments");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedOnAdd();
        entity.Property(e => e.TaskId).IsRequired();
        entity.Property(e => e.UserId).IsRequired();
        entity.Property(e => e.Content).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.CreatedAt).IsRequired();
    });

    // ActivityLog (keep existing configuration)
    // ... existing code ...
}
```

---

### Step 9: Update Login/Register/Comment Mutations

Update remaining mutations that still use old models.

---

#### File: `API/GraphQL/Mutation.cs` (MODIFY)

**Update AuthPayload to use DTO:**

```csharp
// REMOVE old AuthPayload class at bottom
// ADD using for response DTOs at top

public async Task<AuthResponseDto> Login(
    string email,
    string password,
    [Service] TaskManagementDbContext context,
    [Service] TokenService tokenService)
{
    // Get domain User from DbContext (now mapped to Domain.Entities.User)
    var user = await context.Users.FirstOrDefaultAsync(u => u.Email.Value == email);

    if (user == null)
        throw new GraphQLException("Invalid email or password");

    bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    if (!isPasswordValid)
        throw new GraphQLException("Invalid email or password");

    var token = tokenService.GenerateToken(user);

    return new AuthResponseDto(token, user.ToResponseDto());  // ← MAP TO DTO
}

public async Task<AuthResponseDto> Register(...)
{
    // ... validation ...

    // Use domain factory method
    var user = User.Create(email, password, firstName, lastName);

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var token = tokenService.GenerateToken(user);
    return new AuthResponseDto(token, user.ToResponseDto());  // ← MAP TO DTO
}

public async Task<CommentResponseDto> AddComment(
    [Service] TaskManagementDbContext context,
    int taskId,
    int userId,
    string content)
{
    var comment = Comment.Create(taskId, userId, content);  // ← Use domain factory

    context.Comments.Add(comment);
    await context.SaveChangesAsync();

    return comment.ToResponseDto();  // ← MAP TO DTO
}
```

---

### Step 10: Update Queries

Update all queries to return DTOs or domain entities (not old Infrastructure.Models).

---

#### File: `API/GraphQL/Query.cs` (MODIFY)

```csharp
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Mappings;

public async Task<IEnumerable<UserResponseDto>> GetUsers(
    [Service] TaskManagementDbContext context,
    ClaimsPrincipal claimsPrincipal)
{
    var userRole = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;
    if (userRole != "Admin")
        throw new GraphQLException("Unauthorized - Admin only");

    var users = await context.Users.ToListAsync();
    return users.Select(u => u.ToResponseDto());  // ← MAP TO DTO
}

// Update all other queries similarly
```

---

## Acceptance Criteria

### Must Have:

**Code Cleanup:**

- [ ] `dotnet format` executed successfully
- [ ] Zero unused usings remain

**Response DTOs Created (5 files):**

- [ ] UserResponseDto
- [ ] ProjectResponseDto
- [ ] TaskResponseDto
- [ ] CommentResponseDto
- [ ] AuthResponseDto

**Mapping Extensions:**

- [ ] EntityMappingExtensions.cs with ToResponseDto() methods
- [ ] All domain entities can be mapped to DTOs

**Service Interfaces Updated:**

- [ ] IProjectService returns Response DTOs
- [ ] ITaskService returns Response DTOs

**Service Implementations Updated:**

- [ ] ProjectService maps entities → DTOs
- [ ] TaskService maps entities → DTOs

**GraphQL Updated:**

- [ ] Mutations return Response DTOs
- [ ] Queries return Response DTOs
- [ ] AuthPayload replaced with AuthResponseDto

**Old Models Removed:**

- [ ] Infrastructure/Models/User.cs deleted
- [ ] Infrastructure/Models/Project.cs deleted
- [ ] Infrastructure/Models/Task.cs deleted
- [ ] Infrastructure/Models/Comment.cs deleted
- [ ] ActivityLog.cs kept (no domain equivalent)

**DbContext Updated:**

- [ ] DbSets map to Domain entities
- [ ] OnModelCreating configures domain entities
- [ ] Email value object mapped correctly
- [ ] Enums mapped correctly

**Build:**

- [ ] Zero errors
- [ ] Zero warnings (except pre-existing DbContext warning)

**Git Commit:**

- [ ] Committed with message: "feat: cleanup code and add response DTOs (Task 1.6)"

---

## Implementation Notes

### Important:

1. **Domain Factory Methods:**
   - Use `User.Create()`, `Comment.Create()` instead of `new`
   - Ensures validation happens

2. **Email Value Object:**
   - DbContext must map `user.Email.Value` to column
   - Use `OwnsOne()` for value object mapping

3. **Enum Mapping:**
   - Use `.HasConversion<int>()` for TaskStatus and Priority
   - Stores as int in database

4. **Response DTOs:**
   - Return primitive types (int for enums, string for email)
   - Keep simple, no navigation properties

### Watch Out For:

- ⚠️ **Don't delete ActivityLog** - no domain equivalent
- ⚠️ **Update TokenService** - may reference old User model
- ⚠️ **Test Login/Register** - critical to get right
- ⚠️ **Build after each step** - catch errors early

---

## Files Summary

### To Create (6 files):

- `Application/DTOs/Responses/UserResponseDto.cs`
- `Application/DTOs/Responses/ProjectResponseDto.cs`
- `Application/DTOs/Responses/TaskResponseDto.cs`
- `Application/DTOs/Responses/CommentResponseDto.cs`
- `Application/DTOs/Responses/AuthResponseDto.cs`
- `Application/Mappings/EntityMappingExtensions.cs`

### To Modify (6 files):

- `Application/Interfaces/IProjectService.cs`
- `Application/Interfaces/ITaskService.cs`
- `Application/Services/ProjectService.cs`
- `Application/Services/TaskService.cs`
- `API/GraphQL/Mutation.cs`
- `API/GraphQL/Query.cs`
- `Infrastructure/Models/TaskManagementDbContext.cs`

### To Delete (4 files):

- `Infrastructure/Models/User.cs`
- `Infrastructure/Models/Project.cs`
- `Infrastructure/Models/Task.cs`
- `Infrastructure/Models/Comment.cs`

---

## Time Estimate

**3 hours** broken down as:

- 0.1h run dotnet format
- 0.5h create Response DTOs (5 files)
- 0.5h create mapping extensions
- 0.5h update service interfaces/implementations
- 0.5h update GraphQL mutations
- 0.5h update GraphQL queries
- 0.5h update DbContext mappings
- 0.5h delete old models and test

---

## Result

**Architecture Grade:** 8.5/10 → **9.5/10** ✅

**Improvements:**

- ✅ No more dual entity models (clarity)
- ✅ API contract decoupled from domain (flexibility)
- ✅ Clean code (no unused usings)
- ✅ Complete Clean Architecture (all layers proper)

**Ready for Phase 2: Testing!** 🎉
