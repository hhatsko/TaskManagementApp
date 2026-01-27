# Architecture Review & Improvement Plan

## Current Architecture Analysis

### Layer Structure

```
TaskManagementApp/
├── backend/
│   ├── TaskManagement.API/          ✅ Presentation Layer
│   ├── TaskManagement.Domain/       ❌ Empty (Critical Issue)
│   └── TaskManagement.Infrastructure/ ✅ Data Access Layer
```

---

## Critical Architectural Issues

### 1. Empty Domain Layer ❌ **CRITICAL**

**Current State:**

```
TaskManagement.Domain/
├── bin/
├── obj/
└── TaskManagement.Domain.csproj  (only file - no code!)
```

**Impact:**

- Violates Clean Architecture core principle
- No domain logic separation
- No business rule encapsulation
- Cannot unit test business logic
- Poor separation of concerns

**What Should Be There:**

```
TaskManagement.Domain/
├── Entities/
│   ├── User.cs (rich domain model with behavior)
│   ├── Project.cs (business rule methods)
│   ├── Task.cs (status transition logic)
│   └── Comment.cs
├── Interfaces/
│   ├── IProjectRepository.cs
│   ├── ITaskRepository.cs
│   ├── IUserRepository.cs
│   └── IUnitOfWork.cs
├── Services/
│   ├── IProjectService.cs
│   ├── ITaskService.cs
│   └── IUserService.cs
├── ValueObjects/
│   ├── Email.cs
│   ├── TaskStatus.cs (enum with validation)
│   └── Priority.cs
├── Exceptions/
│   ├── DomainException.cs
│   ├── ProjectNotFoundException.cs
│   └── UnauthorizedAccessException.cs
└── Constants/
    └── Roles.cs (instead of magic strings)
```

---

### 2. Missing Repository Pattern ❌ **CRITICAL**

**Current Implementation:**

```csharp
// In GraphQL Mutation.cs - WRONG
public async Task<Project> CreateProject(
    [Service] TaskManagementDbContext context,  // ❌ Direct DbContext injection
    string name)
{
    var project = new Project { Name = name };
    context.Projects.Add(project);  // ❌ Direct data access in presentation layer
    await context.SaveChangesAsync();
    return project;
}
```

**Problems:**

1. GraphQL layer directly coupled to Entity Framework
2. Impossible to unit test without real database
3. Cannot swap data source without changing GraphQL code
4. Violates Dependency Inversion Principle
5. No transaction management
6. No caching strategy possible

**Should Be:**

```csharp
// Domain/Interfaces/IProjectRepository.cs
public interface IProjectRepository
{
    Task<Project> GetByIdAsync(int id);
    Task<IEnumerable<Project>> GetByOwnerIdAsync(int ownerId);
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project> AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

// Infrastructure/Repositories/ProjectRepository.cs
public class ProjectRepository : IProjectRepository
{
    private readonly TaskManagementDbContext _context;

    public ProjectRepository(TaskManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Project> AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        return project;
    }
    // ... other methods
}

// GraphQL Mutation.cs - CORRECT
public async Task<Project> CreateProject(
    [Service] IProjectRepository projectRepository,  // ✅ Depends on abstraction
    [Service] IUnitOfWork unitOfWork,
    string name)
{
    var project = new Project { Name = name };
    await projectRepository.AddAsync(project);
    await unitOfWork.CommitAsync();  // ✅ Explicit transaction
    return project;
}
```

---

### 3. Missing Service Layer ❌ **HIGH PRIORITY**

**Current State:**
All business logic is in GraphQL mutations (presentation layer).

**Example of Business Logic in Wrong Place:**

```csharp
// In Mutation.cs - WRONG LAYER
public async Task<Project> UpdateProject(...)
{
    // ❌ Authorization logic in presentation layer
    var project = await context.Projects.FindAsync(id);
    if (project.OwnerId != userId && userRole != "Admin")
        throw new GraphQLException("Unauthorized");

    // ❌ Validation logic in presentation layer
    if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
        throw new GraphQLException("Invalid name");

    // ❌ Business logic in presentation layer
    project.Name = name.Trim();
    project.UpdatedAt = DateTime.UtcNow;

    // ❌ Data access in presentation layer
    await context.SaveChangesAsync();

    // ❌ Activity logging in presentation layer
    await LogActivity(context, "Project", project.Id, "Updated", userId, changes);
}
```

**Should Be:**

```csharp
// Domain/Services/IProjectService.cs
public interface IProjectService
{
    Task<Project> CreateProjectAsync(int ownerId, string name, string description);
    Task<Project> UpdateProjectAsync(int projectId, int userId, string role, ProjectUpdateDto dto);
    Task DeleteProjectAsync(int projectId, int userId, string role);
    Task<IEnumerable<Project>> GetUserProjectsAsync(int userId, string role);
}

// Domain/Services/ProjectService.cs
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IActivityLogRepository _activityLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public async Task<Project> UpdateProjectAsync(
        int projectId,
        int userId,
        string role,
        ProjectUpdateDto dto)
    {
        // ✅ Business logic in correct layer
        var project = await _projectRepository.GetByIdAsync(projectId)
            ?? throw new ProjectNotFoundException(projectId);

        // ✅ Domain-driven authorization
        project.EnsureCanBeModifiedBy(userId, role);

        // ✅ Domain validation
        project.UpdateDetails(dto.Name, dto.Description);

        // ✅ Activity logging through domain event or service
        await _activityLogRepository.LogUpdateAsync("Project", projectId, userId, dto);

        await _unitOfWork.CommitAsync();

        return project;
    }
}

// GraphQL Mutation.cs - THIN LAYER
public async Task<Project> UpdateProject(
    [Service] IProjectService projectService,
    ClaimsPrincipal claimsPrincipal,
    int id,
    ProjectUpdateDto input)
{
    var userId = claimsPrincipal.GetUserId();
    var role = claimsPrincipal.GetRole();

    // ✅ Just delegates to service
    return await projectService.UpdateProjectAsync(id, userId, role, input);
}
```

---

### 4. Anemic Domain Model ❌ **HIGH PRIORITY**

**Current Entities (Example):**

```csharp
// Infrastructure/Models/Project.cs - ANEMIC
public partial class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual User Owner { get; set; } = null!;
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
```

**Problems:**

- Pure data container (no behavior)
- No encapsulation
- No business rule enforcement
- Validation done externally
- Public setters allow invalid state

**Should Be (Rich Domain Model):**

```csharp
// Domain/Entities/Project.cs - RICH MODEL
public class Project
{
    // ✅ Private setters, encapsulated state
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public int OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public User Owner { get; private set; }
    private readonly List<Task> _tasks = new();
    public IReadOnlyCollection<Task> Tasks => _tasks.AsReadOnly();

    // ✅ Factory method enforces valid creation
    public static Project Create(int ownerId, string name, string? description)
    {
        ValidateName(name);

        return new Project
        {
            OwnerId = ownerId,
            Name = name.Trim(),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    // ✅ Business logic encapsulated
    public void UpdateDetails(string name, string? description)
    {
        ValidateName(name);

        Name = name.Trim();
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    // ✅ Authorization logic in domain
    public void EnsureCanBeModifiedBy(int userId, string role)
    {
        if (OwnerId != userId && role != Roles.Admin)
            throw new UnauthorizedAccessException(
                $"User {userId} cannot modify project {Id}");
    }

    // ✅ Business rule enforcement
    public void AddTask(Task task)
    {
        if (_tasks.Count >= 100)
            throw new DomainException("Project cannot have more than 100 tasks");

        _tasks.Add(task);
        UpdatedAt = DateTime.UtcNow;
    }

    // ✅ Private validation
    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty");

        if (name.Length > 200)
            throw new DomainException("Project name cannot exceed 200 characters");
    }

    // ✅ Private constructor prevents invalid creation
    private Project() { }
}
```

---

### 5. No Unit of Work Pattern ❌

**Current Issue:**

```csharp
// Multiple SaveChanges() calls in single operation
var project = new Project { Name = name };
context.Projects.Add(project);
await context.SaveChangesAsync();  // ❌ First save

await LogActivity(context, ...);  // Creates activity log
await context.SaveChangesAsync();  // ❌ Second save
```

**Problems:**

- No transaction boundary
- Partial commits possible (project saved but activity log fails)
- Poor performance (multiple database round trips)
- Cannot rollback on error

**Should Have:**

```csharp
// Domain/Interfaces/IUnitOfWork.cs
public interface IUnitOfWork : IDisposable
{
    IProjectRepository Projects { get; }
    ITaskRepository Tasks { get; }
    IUserRepository Users { get; }
    IActivityLogRepository ActivityLogs { get; }

    Task<int> CommitAsync();
    Task RollbackAsync();
}

// Infrastructure/UnitOfWork.cs
public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagementDbContext _context;

    public IProjectRepository Projects { get; }
    public ITaskRepository Tasks { get; }
    // ...

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();  // ✅ Single transaction
    }
}

// Usage in Service
public async Task<Project> CreateProjectAsync(...)
{
    var project = await _unitOfWork.Projects.AddAsync(new Project(...));
    await _unitOfWork.ActivityLogs.LogCreateAsync(...);
    await _unitOfWork.CommitAsync();  // ✅ Atomic commit
    return project;
}
```

---

### 6. Magic Strings Throughout ❌

**Current Code:**

```csharp
// Role checks
if (role == "Admin")  // ❌ Magic string
if (user.Role == "User")  // ❌ Magic string

// Status checks
if (task.Status == "Todo")  // ❌ Magic string
task.Status = "InProgress";  // ❌ Magic string

// Priority
task.Priority = "High";  // ❌ Magic string
```

**Should Use Constants/Enums:**

```csharp
// Domain/Constants/Roles.cs
public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

// Domain/ValueObjects/TaskStatus.cs
public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}

// Or value object with validation
public class TaskStatus : ValueObject
{
    public string Value { get; private set; }

    public static readonly TaskStatus Todo = new("Todo");
    public static readonly TaskStatus InProgress = new("InProgress");
    public static readonly TaskStatus Done = new("Done");

    private TaskStatus(string value) => Value = value;

    public static TaskStatus FromString(string value)
    {
        return value switch
        {
            "Todo" => Todo,
            "InProgress" => InProgress,
            "Done" => Done,
            _ => throw new DomainException($"Invalid task status: {value}")
        };
    }
}

// Usage
if (claimsPrincipal.IsInRole(Roles.Admin))  // ✅ Type-safe
task.TransitionTo(TaskStatus.InProgress);  // ✅ Validated
```

---

### 7. No Validation Framework ❌

**Current Validation:**

```csharp
// Duplicated validation in every mutation
if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
    throw new GraphQLException("Invalid name");

if (string.IsNullOrWhiteSpace(email) || email.Length > 255)
    throw new GraphQLException("Invalid email");
```

**Should Use FluentValidation:**

```csharp
// Application/Validators/CreateProjectValidator.cs
public class CreateProjectValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project name is required")
            .MaximumLength(200).WithMessage("Project name cannot exceed 200 characters")
            .Must(BeValidName).WithMessage("Project name contains invalid characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000).When(x => x.Description != null);
    }

    private bool BeValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) &&
               !name.Contains('<') &&
               !name.Contains('>');
    }
}

// Usage in Service
public async Task<Project> CreateProjectAsync(CreateProjectDto dto)
{
    var validator = new CreateProjectValidator();
    var result = await validator.ValidateAsync(dto);

    if (!result.IsValid)
        throw new ValidationException(result.Errors);

    // ... create project
}
```

---

### 8. Configuration Issues ❌

**Current Configuration:**

```csharp
// TaskManagementDbContext.cs
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    #warning To protect potentially sensitive information...
    => optionsBuilder.UseSqlServer(
        "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");
        // ❌ Hardcoded connection string despite warning
```

**Should Be:**

```csharp
// Remove OnConfiguring entirely, use DI configuration

// appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "#{DatabaseConnectionString}#"  // Token for deployment
  }
}

// secrets.json (for development)
{
  "Jwt": {
    "Key": "your-secret-key-here",
    "Issuer": "TaskManagementAPI",
    "Audience": "TaskManagementClient"
  }
}
```

---

## Recommended Architecture

```
┌─────────────────────────────────────────────────────────┐
│                   Presentation Layer                     │
│  (TaskManagement.API - GraphQL, Controllers, DTOs)      │
│                                                          │
│  - GraphQL Queries/Mutations (thin layer)               │
│  - JWT Authentication Middleware                        │
│  - Input DTOs / Output DTOs                             │
│  - Dependency Injection Configuration                   │
└─────────────────────────────────────────────────────────┘
                            ▼
┌─────────────────────────────────────────────────────────┐
│                   Application Layer                      │
│  (TaskManagement.Application - Use Cases, Services)     │
│                                                          │
│  - IProjectService, ITaskService, IUserService          │
│  - Command/Query handlers (CQRS)                        │
│  - FluentValidation validators                          │
│  - Application-specific exceptions                      │
│  - AutoMapper profiles (Entity → DTO)                   │
└─────────────────────────────────────────────────────────┘
                            ▼
┌─────────────────────────────────────────────────────────┐
│                     Domain Layer                         │
│  (TaskManagement.Domain - Business Logic)               │
│                                                          │
│  - Rich Domain Entities (User, Project, Task)           │
│  - Value Objects (Email, TaskStatus, Priority)          │
│  - Domain Services (business logic)                     │
│  - Repository Interfaces (IProjectRepository)           │
│  - Domain Events (ProjectCreated, TaskStatusChanged)    │
│  - Domain Exceptions (DomainException, NotFoundException)│
│  - Constants (Roles, TaskStatuses)                      │
└─────────────────────────────────────────────────────────┘
                            ▼
┌─────────────────────────────────────────────────────────┐
│                 Infrastructure Layer                     │
│  (TaskManagement.Infrastructure - Data Access, External)│
│                                                          │
│  - EF Core DbContext                                    │
│  - Repository Implementations                           │
│  - Unit of Work Implementation                          │
│  - External Services (Email, Storage)                   │
│  - Database Migrations                                  │
└─────────────────────────────────────────────────────────┘
```

---

## SOLID Violations

### 1. Single Responsibility Principle (SRP) ❌

**Violation:**

```csharp
// Mutation.cs handles:
// 1. Input validation
// 2. Authorization
// 3. Business logic
// 4. Data access
// 5. Activity logging
// 6. Response formatting
```

### 2. Open/Closed Principle (OCP) ❌

**Violation:**
Cannot extend behavior without modifying GraphQL mutations.

**Example:** Adding email notification on task creation requires editing Mutation.cs.

### 3. Liskov Substitution Principle (LSP) ⚠️

Not applicable (no inheritance)

### 4. Interface Segregation Principle (ISP) ⚠️

Limited interfaces, but not violating this one.

### 5. Dependency Inversion Principle (DIP) ❌ **CRITICAL**

**Violation:**

```csharp
// High-level GraphQL layer depends on low-level DbContext
public async Task<Project> CreateProject(
    [Service] TaskManagementDbContext context)  // ❌ Depends on concrete implementation
{
    context.Projects.Add(project);
}
```

**Should depend on abstractions:**

```csharp
public async Task<Project> CreateProject(
    [Service] IProjectRepository repository)  // ✅ Depends on abstraction
{
    await repository.AddAsync(project);
}
```

---

## Summary

**Critical Issues:**

1. ❌ Empty Domain layer (claimed in docs but not implemented)
2. ❌ No Repository pattern (claimed but not implemented)
3. ❌ No Service layer (business logic in GraphQL mutations)
4. ❌ Anemic domain model (entities are data containers)
5. ❌ Direct DbContext injection (violates DIP)
6. ❌ No Unit of Work (multiple SaveChanges calls)
7. ❌ Magic strings everywhere (no constants/enums)
8. ❌ Hardcoded connection string (security risk)

**Impact:**

- Impossible to unit test business logic
- Cannot swap data sources
- Poor separation of concerns
- Violates Clean Architecture principles
- Not maintainable long-term
- Not production-ready

**Recommendation:**
This architecture needs **significant refactoring** before it can be considered mid/senior level work. The patterns are claimed in documentation but not actually implemented.
