# Task 1.3: Implement Unit of Work Pattern

**Priority:** P0 (Critical - Blocking)  
**Estimated Time:** 2 hours  
**Dependencies:** Task 1.2 (Repository Pattern) ✅ Complete  
**Blocks:** Task 1.4 (Service Layer)

---

## Context

### Current State

- Domain layer with rich entities ✅
- Repository Pattern implemented ✅
- Repositories registered in DI container ✅
- Each repository can save independently
- **Problem:** No transaction coordination across multiple repositories

### Problem

**Scenario:** Creating a project with initial tasks

```csharp
// PROBLEM: What if CreateTask fails after CreateProject succeeds?
var project = await projectRepo.AddAsync(Project.Create(...));
await context.SaveChangesAsync(); // Project saved

var task = await taskRepo.AddAsync(Task.Create(...));
await context.SaveChangesAsync(); // If this fails, project already saved! ❌
```

**Issues:**

- No transaction coordination between repositories
- Partial saves leave database in inconsistent state
- Each repository calls `SaveChangesAsync()` independently
- No way to rollback all changes as a unit
- Violates atomicity principle (all-or-nothing)

### Goal

Implement **Unit of Work Pattern** to:

- Coordinate changes across multiple repositories
- Single `SaveChangesAsync()` call at end of operation
- Automatic rollback on failure (transaction safety)
- Ensure data consistency across entities
- Prepare for service layer (Task 1.4)

### Reference

- Review: `docs/review/02_ARCHITECTURE_REVIEW.md` (Section: "Missing Unit of Work")
- Improvement Plan: `docs/review/03_IMPROVEMENT_PLAN.md` (Task 1.3)

---

## What to Create

### Architecture Overview

```
Service Layer (Task 1.4 - Future)
    ↓ depends on
IUnitOfWork (coordinates repositories)
    ↓ provides access to
IProjectRepository, ITaskRepository, etc.
    ↓ uses
DbContext (single SaveChangesAsync call)
```

**Key Principle:** Unit of Work owns DbContext and coordinates all repository operations.

---

## Implementation Plan

### Step 1: Create Unit of Work Interface (Domain Layer)

Create interface in `TaskManagement.Domain/Interfaces/` that defines transaction coordination.

---

#### File: `Domain/Interfaces/IUnitOfWork.cs`

**Purpose:** Transaction coordination contract

```csharp
namespace TaskManagement.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface for coordinating repository operations.
/// Ensures all changes are saved together as a single transaction.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Gets the Project repository.
    /// </summary>
    IProjectRepository Projects { get; }

    /// <summary>
    /// Gets the Task repository.
    /// </summary>
    ITaskRepository Tasks { get; }

    /// <summary>
    /// Gets the User repository.
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// Gets the Comment repository.
    /// </summary>
    ICommentRepository Comments { get; }

    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// </summary>
    /// <returns>Number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
```

---

### Step 2: Create Unit of Work Implementation (Infrastructure Layer)

Implement interface in `TaskManagement.Infrastructure/Persistence/` using EF Core.

---

#### File: `Infrastructure/Persistence/UnitOfWork.cs`

**Purpose:** EF Core implementation of Unit of Work

```csharp
using Microsoft.EntityFrameworkCore.Storage;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Models;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation using EF Core.
/// Coordinates repository operations and manages transactions.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagementDbContext _context;
    private IDbContextTransaction? _transaction;

    // Lazy initialization of repositories
    private IProjectRepository? _projects;
    private ITaskRepository? _tasks;
    private IUserRepository? _users;
    private ICommentRepository? _comments;

    public UnitOfWork(TaskManagementDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets the Project repository (lazy initialized).
    /// </summary>
    public IProjectRepository Projects
    {
        get
        {
            _projects ??= new ProjectRepository(_context);
            return _projects;
        }
    }

    /// <summary>
    /// Gets the Task repository (lazy initialized).
    /// </summary>
    public ITaskRepository Tasks
    {
        get
        {
            _tasks ??= new TaskRepository(_context);
            return _tasks;
        }
    }

    /// <summary>
    /// Gets the User repository (lazy initialized).
    /// </summary>
    public IUserRepository Users
    {
        get
        {
            _users ??= new UserRepository(_context);
            return _users;
        }
    }

    /// <summary>
    /// Gets the Comment repository (lazy initialized).
    /// </summary>
    public ICommentRepository Comments
    {
        get
        {
            _comments ??= new CommentRepository(_context);
            return _comments;
        }
    }

    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);

            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Disposes the Unit of Work and releases resources.
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
```

---

### Step 3: Register Unit of Work in DI Container

Update `Program.cs` in `TaskManagement.API` to register Unit of Work.

---

#### File: `API/Program.cs` (Modification)

**Replace repository registrations:**

```csharp
// BEFORE (Task 1.2):
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// AFTER (Task 1.3):
// Register Unit of Work (provides access to all repositories)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Keep individual repository registrations for backward compatibility
// (GraphQL mutations still use them directly until Task 1.4)
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
```

**Add using statements:**

```csharp
using TaskManagement.Infrastructure.Persistence;
```

**Full section should look like:**

```csharp
// Database
builder.Services.AddDbContext<TaskManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Unit of Work (NEW)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Repositories (keep for backward compatibility until Task 1.4)
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
```

---

## Acceptance Criteria

### Must Have (All required for approval):

**Unit of Work Interface Created (Domain Layer):**

- [ ] `Domain/Interfaces/IUnitOfWork.cs` created
- [ ] Exposes all 4 repository properties (Projects, Tasks, Users, Comments)
- [ ] Exposes `SaveChangesAsync()` method
- [ ] Exposes transaction methods (BeginTransaction, Commit, Rollback)
- [ ] Implements `IDisposable` for resource cleanup
- [ ] XML documentation on all members

**Unit of Work Implementation Created (Infrastructure Layer):**

- [ ] `Infrastructure/Persistence/UnitOfWork.cs` created
- [ ] All repository properties use lazy initialization (null-coalescing)
- [ ] Single DbContext instance shared by all repositories
- [ ] `SaveChangesAsync` calls `_context.SaveChangesAsync()`
- [ ] Transaction methods implemented correctly
- [ ] `Dispose` method releases transaction and context
- [ ] XML documentation on all members

**Dependency Injection:**

- [ ] `IUnitOfWork` registered in `Program.cs` with `AddScoped`
- [ ] Individual repositories kept for backward compatibility
- [ ] Using statement added for `TaskManagement.Infrastructure.Persistence`

**Code Quality:**

- [ ] Interface in Domain layer (not Infrastructure)
- [ ] Implementation in Infrastructure/Persistence folder
- [ ] Lazy initialization prevents unnecessary repository creation
- [ ] Transaction safety (rollback on exception)
- [ ] Proper resource disposal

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

- [ ] Changes committed with message: "feat: implement unit of work pattern (Task 1.3)"
- [ ] Commit includes 2 new files + 1 modification

---

## Implementation Notes

### Important Guidelines:

1. **Lazy Initialization:** Use `??=` operator for repository properties

   ```csharp
   public IProjectRepository Projects => _projects ??= new ProjectRepository(_context);
   ```

2. **Single DbContext:** All repositories share the same DbContext instance
   - Ensures change tracking works across repositories
   - Enables single SaveChangesAsync call

3. **Transaction Safety:** Always rollback on exception

   ```csharp
   try { await CommitAsync(); }
   catch { await RollbackAsync(); throw; }
   finally { await DisposeAsync(); }
   ```

4. **Dispose Pattern:** Properly dispose transaction and context
   - Prevents connection leaks
   - Releases database locks

5. **Backward Compatibility:** Keep individual repository registrations
   - GraphQL mutations still use them (until Task 1.4)
   - Services will use UnitOfWork (Task 1.4)

### Watch Out For:

- ⚠️ **Don't** create new DbContext instances in repositories (use UnitOfWork's context)
- ⚠️ **Don't** call SaveChangesAsync in repositories (only in UnitOfWork)
- ⚠️ **Don't** forget to dispose transaction and context
- ⚠️ **Don't** remove individual repository registrations (needed until Task 1.4)
- ⚠️ **Don't** forget lazy initialization (prevents unnecessary instantiation)

### Design Patterns Used:

1. **Unit of Work Pattern:** Coordinates repository operations
2. **Lazy Initialization:** Repositories created only when accessed
3. **Transaction Pattern:** BeginTransaction → Commit/Rollback
4. **Dispose Pattern:** Proper resource cleanup

### Usage Example (Task 1.4 - Future):

```csharp
// Service Layer (Task 1.4 will implement this)
public class ProjectService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Project> CreateProjectWithTasksAsync(...)
    {
        // All operations share same DbContext
        var project = await _unitOfWork.Projects.AddAsync(...);
        var task1 = await _unitOfWork.Tasks.AddAsync(...);
        var task2 = await _unitOfWork.Tasks.AddAsync(...);

        // Single SaveChangesAsync - all or nothing!
        await _unitOfWork.SaveChangesAsync();

        return project;
    }
}
```

---

## Files Summary

### To Create (2 new files):

**Domain Interface (1 file):**

- `Domain/Interfaces/IUnitOfWork.cs`

**Infrastructure Implementation (1 file):**

- `Infrastructure/Persistence/UnitOfWork.cs`

### To Modify (1 file):

- `API/Program.cs` - Add UnitOfWork DI registration + using statement

### To Delete:

- None

---

## Time Estimate

**2 hours** broken down as:

- 0.5h creating IUnitOfWork interface
- 1h creating UnitOfWork implementation with transaction support
- 0.25h updating Program.cs and testing DI
- 0.25h testing builds and creating review request

---

## Next Steps After Completion

1. **Build:** Run `dotnet build` in solution root
2. **Verify DI:** Check Program.cs has UnitOfWork registration
3. **Review Request:** Create `docs/refactoring/tasks/review-1.3.md`
4. **Commit:** Git commit with proper message
5. **Notify:** Tell Architect "Task 1.3 implementation complete, ready for review"

---

## Migration Notes

**IMPORTANT:** This task creates Unit of Work but does NOT yet use it in GraphQL mutations.

**Current State After Task 1.3:**

- ✅ Unit of Work created and registered in DI
- ✅ Individual repositories still registered (backward compatibility)
- ❌ GraphQL mutations still use individual repositories directly (will change in Task 1.4)

**Why?**

- Task 1.4 (Service Layer) will create services that USE UnitOfWork
- GraphQL mutations will be refactored to call services (not repositories)
- Services coordinate multiple repositories via UnitOfWork

**For Now:** UnitOfWork is available but not consumed yet. This is expected.

---

## Testing Checklist (Manual for Now):

Since we don't have unit tests yet (Task 2.2), manually verify:

1. Can you inject `IUnitOfWork` into a class? ✅
2. Does `unitOfWork.Projects` return a repository? Should return ✅
3. Does build succeed? Must be ✅
4. Are both files in correct layers? Must be ✅

---

**Ready to implement! 🚀**

Switch to **Developer Session** and use this specification to implement the Unit of Work pattern.
