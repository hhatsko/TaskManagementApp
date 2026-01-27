# Task 1.2: Implement Repository Pattern

**Priority:** P0 (Critical - Blocking)  
**Estimated Time:** 3 hours  
**Dependencies:** Task 1.1 (Domain Layer) ✅ Complete  
**Blocks:** Task 1.3 (Unit of Work)

---

## Context

### Current State

- Domain layer complete with rich entities ✅
- Infrastructure layer has `TaskManagementDbContext` with EF Core entities
- GraphQL mutations inject `DbContext` directly (tight coupling)
- No abstraction between business logic and data access
- Cannot unit test without database

### Problem

- **Tight Coupling:** GraphQL → DbContext (violates Dependency Inversion)
- **No Abstraction:** Business logic depends on EF Core implementation
- **Untestable:** Cannot mock data access for unit tests
- **Violates Clean Architecture:** Infrastructure details leak to outer layers

### Goal

Implement **Repository Pattern** to:

- Abstract data access behind interfaces
- Enable dependency injection and mocking
- Follow Dependency Inversion Principle (depend on abstractions)
- Prepare for Unit of Work pattern (Task 1.3)

### Reference

- Review: `docs/review/02_ARCHITECTURE_REVIEW.md` (Section: "Missing Repository Pattern")
- Improvement Plan: `docs/review/03_IMPROVEMENT_PLAN.md` (Task 1.2)

---

## What to Create

### Architecture Overview

```
Domain Layer (defines interfaces)
    ↓ depends on
    IProjectRepository, ITaskRepository, etc.
    ↑ implemented by
Infrastructure Layer (implements interfaces)
    ProjectRepository, TaskRepository, etc.
    Uses: DbContext (EF Core)
```

**Key Principle:** Domain defines interfaces, Infrastructure implements them.

---

## Implementation Plan

### Step 1: Create Repository Interfaces (Domain Layer)

Create interfaces in `TaskManagement.Domain/Interfaces/` that define data access contracts.

---

#### File: `Domain/Interfaces/IRepository.cs`

**Purpose:** Generic base interface for all repositories

```csharp
namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Generic repository interface for basic CRUD operations.
/// </summary>
/// <typeparam name="T">Domain entity type</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Gets an entity by its ID.
    /// </summary>
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all entities.
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity.
    /// </summary>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an entity.
    /// </summary>
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
}
```

---

#### File: `Domain/Interfaces/IProjectRepository.cs`

**Purpose:** Project-specific queries

```csharp
using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Repository interface for Project entity with custom queries.
/// </summary>
public interface IProjectRepository : IRepository<Project>
{
    /// <summary>
    /// Gets all projects owned by a specific user.
    /// </summary>
    Task<IEnumerable<Project>> GetByOwnerIdAsync(int ownerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a project with all related tasks loaded.
    /// </summary>
    Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a project exists by ID.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
```

---

#### File: `Domain/Interfaces/ITaskRepository.cs`

**Purpose:** Task-specific queries

```csharp
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Repository interface for Task entity with custom queries.
/// </summary>
public interface ITaskRepository : IRepository<Task>
{
    /// <summary>
    /// Gets all tasks for a specific project.
    /// </summary>
    Task<IEnumerable<Task>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all tasks assigned to a specific user.
    /// </summary>
    Task<IEnumerable<Task>> GetByAssignedUserIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets tasks by status for a project.
    /// </summary>
    Task<IEnumerable<Task>> GetByProjectAndStatusAsync(
        int projectId,
        TaskStatus status,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a task with all related comments loaded.
    /// </summary>
    Task<Task?> GetByIdWithCommentsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a task exists by ID.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
```

---

#### File: `Domain/Interfaces/IUserRepository.cs`

**Purpose:** User-specific queries

```csharp
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Repository interface for User entity with custom queries.
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Gets a user by email address.
    /// </summary>
    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a user by email string (for authentication).
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a user exists with the given email.
    /// </summary>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all users with a specific role.
    /// </summary>
    Task<IEnumerable<User>> GetByRoleAsync(string role, CancellationToken cancellationToken = default);
}
```

---

#### File: `Domain/Interfaces/ICommentRepository.cs`

**Purpose:** Comment-specific queries

```csharp
using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Repository interface for Comment entity with custom queries.
/// </summary>
public interface ICommentRepository : IRepository<Comment>
{
    /// <summary>
    /// Gets all comments for a specific task.
    /// </summary>
    Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all comments by a specific user.
    /// </summary>
    Task<IEnumerable<Comment>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}
```

---

### Step 2: Create Repository Implementations (Infrastructure Layer)

Implement interfaces in `TaskManagement.Infrastructure/Repositories/` using EF Core.

---

#### File: `Infrastructure/Repositories/Repository.cs`

**Purpose:** Generic base repository implementation

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Generic repository implementation using EF Core.
/// </summary>
/// <typeparam name="T">Domain entity type</typeparam>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly TaskManagementDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(TaskManagementDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask; // EF Core Update is synchronous
    }

    public virtual async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Remove(entity);
        await Task.CompletedTask; // EF Core Remove is synchronous
    }
}
```

---

#### File: `Infrastructure/Repositories/ProjectRepository.cs`

**Purpose:** Project repository with EF Core queries

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Project entity.
/// </summary>
public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Project>> GetByOwnerIdAsync(int ownerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
    }
}
```

---

#### File: `Infrastructure/Repositories/TaskRepository.cs`

**Purpose:** Task repository with EF Core queries

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Task entity.
/// </summary>
public class TaskRepository : Repository<Task>, ITaskRepository
{
    public TaskRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Task>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Task>> GetByAssignedUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.AssignedToId == userId)
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Task>> GetByProjectAndStatusAsync(
        int projectId,
        TaskStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(t => t.ProjectId == projectId && t.Status == status)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Task?> GetByIdWithCommentsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(t => t.Id == id, cancellationToken);
    }
}
```

---

#### File: `Infrastructure/Repositories/UserRepository.cs`

**Purpose:** User repository with EF Core queries

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for User entity.
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await GetByEmailAsync(email.Value, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email.Value == normalizedEmail, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _dbSet
            .AnyAsync(u => u.Email.Value == normalizedEmail, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(string role, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.Role == role)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync(cancellationToken);
    }
}
```

---

#### File: `Infrastructure/Repositories/CommentRepository.cs`

**Purpose:** Comment repository with EF Core queries

```csharp
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Comment entity.
/// </summary>
public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(TaskManagementDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Comment>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
```

---

### Step 3: Register Repositories in DI Container

Update `Program.cs` in `TaskManagement.API` to register repositories.

---

#### File: `API/Program.cs` (Modification)

**Add after DbContext registration:**

```csharp
// Register repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
```

**Full section should look like:**

```csharp
// Database
builder.Services.AddDbContext<TaskManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories (NEW)
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
```

---

## Acceptance Criteria

### Must Have (All required for approval):

**Repository Interfaces Created (Domain Layer):**

- [ ] `Domain/Interfaces/IRepository.cs` - Generic base interface
- [ ] `Domain/Interfaces/IProjectRepository.cs` - Project-specific queries
- [ ] `Domain/Interfaces/ITaskRepository.cs` - Task-specific queries
- [ ] `Domain/Interfaces/IUserRepository.cs` - User-specific queries
- [ ] `Domain/Interfaces/ICommentRepository.cs` - Comment-specific queries

**Repository Implementations Created (Infrastructure Layer):**

- [ ] `Infrastructure/Repositories/Repository.cs` - Generic base implementation
- [ ] `Infrastructure/Repositories/ProjectRepository.cs` - Project repository
- [ ] `Infrastructure/Repositories/TaskRepository.cs` - Task repository
- [ ] `Infrastructure/Repositories/UserRepository.cs` - User repository
- [ ] `Infrastructure/Repositories/CommentRepository.cs` - Comment repository

**Dependency Injection:**

- [ ] All repositories registered in `Program.cs`
- [ ] Repositories use `AddScoped` lifetime (one instance per request)

**Code Quality:**

- [ ] All interfaces in Domain layer (not Infrastructure)
- [ ] All implementations in Infrastructure/Repositories folder
- [ ] XML documentation on all public methods
- [ ] Async/await pattern used throughout
- [ ] CancellationToken support on all async methods

**Build & Compile:**

- [ ] Domain project builds successfully
- [ ] Infrastructure project builds successfully
- [ ] API project builds successfully
- [ ] Zero build errors or warnings

**Project References:**

- [ ] Infrastructure references Domain ✅ (already exists)
- [ ] API references Infrastructure ✅ (already exists)
- [ ] Domain has NO references to Infrastructure ✅ (verify)

**Git Commit:**

- [ ] Changes committed with message: "feat: implement repository pattern (Task 1.2)"
- [ ] Commit includes all 11 files (5 interfaces + 5 implementations + 1 modification)

---

## Implementation Notes

### Important Guidelines:

1. **Interfaces in Domain:** Repository interfaces belong in Domain layer (abstractions)
2. **Implementations in Infrastructure:** Repository classes belong in Infrastructure layer (concrete implementations)
3. **Generic Repository:** Use generic `Repository<T>` for common CRUD operations
4. **Specific Repositories:** Inherit from generic and add custom queries
5. **Async All The Way:** All repository methods should be async (EF Core best practice)
6. **CancellationToken:** Include CancellationToken on all async methods
7. **No Business Logic:** Repositories only query/save data, no validation or business rules

### Watch Out For:

- ⚠️ **Don't** put repository interfaces in Infrastructure (they belong in Domain)
- ⚠️ **Don't** make repositories expose `IQueryable<T>` (breaks encapsulation)
- ⚠️ **Don't** put business logic in repositories (belongs in domain entities or services)
- ⚠️ **Don't** forget to register repositories in DI container
- ⚠️ **Don't** use `DbSet<T>` directly in GraphQL mutations anymore (use repositories)

### Design Patterns Used:

1. **Repository Pattern:** Abstracts data access
2. **Dependency Inversion Principle:** Depend on IRepository, not concrete Repository
3. **Generic Repository:** Base implementation for common operations
4. **Template Method:** Specific repositories extend generic repository

### Testing Checklist (Manual for Now):

Since we don't have unit tests yet (Task 2.2), manually verify:

1. Can you inject `IProjectRepository` into a class? ✅
2. Does `GetByIdAsync(1)` return data? Should return ✅
3. Does build succeed? Must be ✅
4. Are interfaces in Domain layer? Must be ✅

---

## Files Summary

### To Create (10 new files):

**Domain Interfaces (5 files):**

- `Domain/Interfaces/IRepository.cs`
- `Domain/Interfaces/IProjectRepository.cs`
- `Domain/Interfaces/ITaskRepository.cs`
- `Domain/Interfaces/IUserRepository.cs`
- `Domain/Interfaces/ICommentRepository.cs`

**Infrastructure Implementations (5 files):**

- `Infrastructure/Repositories/Repository.cs`
- `Infrastructure/Repositories/ProjectRepository.cs`
- `Infrastructure/Repositories/TaskRepository.cs`
- `Infrastructure/Repositories/UserRepository.cs`
- `Infrastructure/Repositories/CommentRepository.cs`

### To Modify (1 file):

- `API/Program.cs` - Add repository DI registration (4 lines)

### To Delete:

- None

---

## Time Estimate

**3 hours** broken down as:

- 1h creating repository interfaces (5 files)
- 1.5h creating repository implementations (5 files)
- 0.25h updating Program.cs and testing DI
- 0.25h testing builds and creating review request

---

## Next Steps After Completion

1. **Build:** Run `dotnet build` in solution root
2. **Verify DI:** Check Program.cs has all 4 repository registrations
3. **Review Request:** Create `docs/refactoring/tasks/review-1.2.md`
4. **Commit:** Git commit with proper message
5. **Notify:** Tell Architect "Task 1.2 implementation complete, ready for review"

---

## Migration Notes

**IMPORTANT:** This task creates repositories but does NOT yet refactor GraphQL mutations to use them.

**Current State After Task 1.2:**

- ✅ Repositories created and registered in DI
- ❌ GraphQL mutations still use DbContext directly (will change in Task 1.4)

**Why?**

- Task 1.3 (Unit of Work) is needed first
- Task 1.4 (Service Layer) will refactor mutations to use repositories + UnitOfWork

**For Now:** Repositories are available but not used yet. This is expected.

---

**Ready to implement! 🚀**

Switch to **Developer Session** and use this specification to implement the repository pattern.
