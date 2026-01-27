# Task 1.5: Implement Input Validation with FluentValidation

**Priority:** P0 (Critical - Completes Phase 1)  
**Estimated Time:** 2 hours  
**Dependencies:** Task 1.4 (Application Services) ✅  
**Completes:** Phase 1 - Critical Architecture Fixes

---

## Context

### Current State

- Application Service Layer implemented ✅
- DTOs created for all operations ✅
- Services handle business logic ✅
- **NO input validation** (PROBLEM)
- Validation scattered or missing (PROBLEM)

### Problem

**Current Situation:**

```csharp
// Services receive DTOs with no validation
public async Task<Project> CreateProjectAsync(CreateProjectDto dto, ...)
{
    // What if dto.Name is null? Empty? Too long?
    // What if dto.Name contains SQL injection?
    // Services must validate OR trust callers (dangerous!)

    var project = Project.Create(ownerId, dto.Name, dto.Description);
    // Domain throws exceptions for invalid data
    // But exceptions are expensive and not user-friendly
}
```

**Problems:**

- ❌ No early validation (waste processing for invalid data)
- ❌ Domain exceptions for validation (expensive, poor UX)
- ❌ No consistent validation format
- ❌ Poor error messages for users
- ❌ Security risk (no input sanitization)

### Goal

Implement **FluentValidation** to:

- Validate DTOs before they reach services
- Provide clear, user-friendly error messages
- Centralize validation rules
- Fail fast (before expensive operations)
- Enable reusable validation logic
- Follow industry best practices

### Reference

- Review: `docs/review/02_ARCHITECTURE_REVIEW.md` (Section: "Input Validation")
- Improvement Plan: `docs/review/03_IMPROVEMENT_PLAN.md` (Task 1.5)
- FluentValidation Docs: https://docs.fluentvalidation.net/

---

## What to Create

### Architecture Overview

```
GraphQL Mutation receives input
    ↓
Create DTO
    ↓
Validate DTO (FluentValidation) ← NEW!
    ↓ if valid
Service processes request
    ↓
Success response
```

**Key Principle:** Validate at the boundary (GraphQL layer), not in services or domain.

---

## Implementation Plan

### Step 1: Install FluentValidation

Add FluentValidation to Application project (validators belong with DTOs).

---

#### Terminal Command: Add NuGet Package

```powershell
cd C:\ze_courses\TaskManagementApp\backend\TaskManagement.Application
dotnet add package FluentValidation
dotnet add package FluentValidation.DependencyInjectionExtensions
```

#### Terminal Command: Add to API Project

```powershell
cd ../TaskManagement.API
dotnet add package FluentValidation.AspNetCore
```

---

### Step 2: Create Validators

Create validators in `TaskManagement.Application/Validators/`.

---

#### File: `Application/Validators/CreateProjectDtoValidator.cs`

**Purpose:** Validate CreateProjectDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for CreateProjectDto.
/// </summary>
public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Project name is required.")
            .MaximumLength(200)
            .WithMessage("Project name must not exceed 200 characters.")
            .Matches(@"^[a-zA-Z0-9\s\-_\.]+$")
            .WithMessage("Project name can only contain letters, numbers, spaces, hyphens, underscores, and periods.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Project description must not exceed 1000 characters.")
            .When(x => x.Description != null);
    }
}
```

---

#### File: `Application/Validators/UpdateProjectDtoValidator.cs`

**Purpose:** Validate UpdateProjectDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for UpdateProjectDto.
/// </summary>
public class UpdateProjectDtoValidator : AbstractValidator<UpdateProjectDto>
{
    public UpdateProjectDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Project ID must be greater than 0.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Project name is required.")
            .MaximumLength(200)
            .WithMessage("Project name must not exceed 200 characters.")
            .Matches(@"^[a-zA-Z0-9\s\-_\.]+$")
            .WithMessage("Project name can only contain letters, numbers, spaces, hyphens, underscores, and periods.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Project description must not exceed 1000 characters.")
            .When(x => x.Description != null);
    }
}
```

---

#### File: `Application/Validators/CreateTaskDtoValidator.cs`

**Purpose:** Validate CreateTaskDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for CreateTaskDto.
/// </summary>
public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.ProjectId)
            .GreaterThan(0)
            .WithMessage("Project ID must be greater than 0.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Task title is required.")
            .MaximumLength(200)
            .WithMessage("Task title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Task description must not exceed 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Invalid priority value. Must be Low (0), Medium (1), High (2), or Critical (3).");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);
    }
}
```

---

#### File: `Application/Validators/UpdateTaskDtoValidator.cs`

**Purpose:** Validate UpdateTaskDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for UpdateTaskDto.
/// </summary>
public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Task ID must be greater than 0.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Task title is required.")
            .MaximumLength(200)
            .WithMessage("Task title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Task description must not exceed 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Invalid priority value. Must be Low (0), Medium (1), High (2), or Critical (3).");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);
    }
}
```

---

#### File: `Application/Validators/UpdateTaskStatusDtoValidator.cs`

**Purpose:** Validate UpdateTaskStatusDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for UpdateTaskStatusDto.
/// </summary>
public class UpdateTaskStatusDtoValidator : AbstractValidator<UpdateTaskStatusDto>
{
    public UpdateTaskStatusDtoValidator()
    {
        RuleFor(x => x.TaskId)
            .GreaterThan(0)
            .WithMessage("Task ID must be greater than 0.");

        RuleFor(x => x.NewStatus)
            .IsInEnum()
            .WithMessage("Invalid status value. Must be ToDo (0), InProgress (1), InReview (2), or Done (3).");
    }
}
```

---

#### File: `Application/Validators/CreateCommentDtoValidator.cs`

**Purpose:** Validate CreateCommentDto input

```csharp
using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators;

/// <summary>
/// Validator for CreateCommentDto.
/// </summary>
public class CreateCommentDtoValidator : AbstractValidator<CreateCommentDto>
{
    public CreateCommentDtoValidator()
    {
        RuleFor(x => x.TaskId)
            .GreaterThan(0)
            .WithMessage("Task ID must be greater than 0.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Comment content is required.")
            .MaximumLength(2000)
            .WithMessage("Comment content must not exceed 2000 characters.");
    }
}
```

---

### Step 3: Register Validators in DI Container

Update `Program.cs` in `TaskManagement.API` to register validators.

---

#### File: `API/Program.cs` (Modification)

**Add using statement:**

```csharp
using FluentValidation;
```

**Add validator registrations after Application Services:**

```csharp
// FluentValidation (NEW)
builder.Services.AddValidatorsFromAssemblyContaining<CreateProjectDtoValidator>();
```

**Full section should look like:**

```csharp
// Application Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();

// FluentValidation (NEW)
builder.Services.AddValidatorsFromAssemblyContaining<CreateProjectDtoValidator>();
```

**Note:** `AddValidatorsFromAssemblyContaining<T>()` automatically registers ALL validators from the Application assembly. This is cleaner than registering each validator individually.

---

### Step 4: Use Validators in GraphQL Mutations

Update GraphQL mutations to validate DTOs before calling services.

---

#### File: `API/GraphQL/Mutation.cs` (MAJOR REFACTOR)

**Add using statements:**

```csharp
using FluentValidation;
```

**Pattern for validation:**

```csharp
// Before (No validation):
var dto = new CreateProjectDto(name, description);
return await projectService.CreateProjectAsync(dto, userId);

// After (With validation):
var dto = new CreateProjectDto(name, description);

// Validate DTO
var validator = new CreateProjectDtoValidator();
var validationResult = await validator.ValidateAsync(dto);
if (!validationResult.IsValid)
{
    var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
    throw new GraphQLException(errors);
}

return await projectService.CreateProjectAsync(dto, userId);
```

**However, better approach using DI:**

```csharp
public async Task<Project> CreateProject(
    string name,
    string? description,
    [Service] IProjectService projectService,
    [Service] IValidator<CreateProjectDto> validator, // Inject validator
    ClaimsPrincipal claimsPrincipal)
{
    var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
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
```

**Complete refactored Mutation.cs (with validation):**

```csharp
using HotChocolate;
using HotChocolate.Authorization;
using System.Security.Claims;
using TaskManagement.Domain.Entities;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using FluentValidation;

namespace TaskManagement.API.GraphQL;

public class Mutation
{
    // ===== PROJECT MUTATIONS =====

    [Authorize]
    public async Task<Project> CreateProject(
        string name,
        string? description,
        [Service] IProjectService projectService,
        [Service] IValidator<CreateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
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

    [Authorize]
    public async Task<Project> UpdateProject(
        int id,
        string name,
        string? description,
        [Service] IProjectService projectService,
        [Service] IValidator<UpdateProjectDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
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

    [Authorize]
    public async Task<bool> DeleteProject(
        int id,
        [Service] IProjectService projectService,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // No DTO to validate (just an ID parameter)
        if (id <= 0)
            throw new GraphQLException("Project ID must be greater than 0.");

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
        DateTime? dueDate,
        [Service] ITaskService taskService,
        [Service] IValidator<CreateTaskDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var dto = new CreateTaskDto(
            projectId,
            title,
            description,
            (Domain.ValueObjects.Priority)priority,
            dueDate);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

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
        [Service] IValidator<UpdateTaskDto> validator,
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

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

        return await taskService.UpdateTaskAsync(dto, userId, role);
    }

    [Authorize]
    public async Task<Task> UpdateTaskStatus(
        int taskId,
        int status,
        [Service] ITaskService taskService,
        [Service] IValidator<UpdateTaskStatusDto> validator,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = int.Parse(claimsPrincipal.FindFirst("userId")!.Value);
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        var dto = new UpdateTaskStatusDto(
            taskId,
            (Domain.ValueObjects.TaskStatus)status);

        // Validate
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new GraphQLException(errors);
        }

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
        var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

        // Simple validation
        if (taskId <= 0)
            throw new GraphQLException("Task ID must be greater than 0.");
        if (assignedToId.HasValue && assignedToId.Value <= 0)
            throw new GraphQLException("Assignee ID must be greater than 0.");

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

        // Simple validation
        if (id <= 0)
            throw new GraphQLException("Task ID must be greater than 0.");

        await taskService.DeleteTaskAsync(id, userId, role);
        return true;
    }

    // Note: Keep existing Login, Register, and Comment mutations as-is
    // They can be enhanced with validation in a future task if needed
}
```

---

## Acceptance Criteria

### Must Have (All required for approval):

**NuGet Packages Installed:**

- [ ] FluentValidation added to Application project
- [ ] FluentValidation.DependencyInjectionExtensions added to Application project
- [ ] FluentValidation.AspNetCore added to API project

**Validators Created (6 files):**

- [ ] `CreateProjectDtoValidator.cs` - validates name (required, max 200, alphanumeric), description (max 1000)
- [ ] `UpdateProjectDtoValidator.cs` - validates id (>0), name (required, max 200, alphanumeric), description (max 1000)
- [ ] `CreateTaskDtoValidator.cs` - validates projectId (>0), title (required, max 200), description (max 2000), priority (enum), dueDate (future)
- [ ] `UpdateTaskDtoValidator.cs` - validates id (>0), title (required, max 200), description (max 2000), priority (enum), dueDate (future)
- [ ] `UpdateTaskStatusDtoValidator.cs` - validates taskId (>0), newStatus (enum)
- [ ] `CreateCommentDtoValidator.cs` - validates taskId (>0), content (required, max 2000)

**Validation Rules:**

- [ ] All required fields validated with NotEmpty()
- [ ] All string lengths validated with MaximumLength()
- [ ] All IDs validated with GreaterThan(0)
- [ ] All enums validated with IsInEnum()
- [ ] DueDate validated with GreaterThan(DateTime.UtcNow)
- [ ] Project name restricted to safe characters (alphanumeric + space, hyphen, underscore, period)

**Dependency Injection:**

- [ ] Validators registered in `Program.cs` using `AddValidatorsFromAssemblyContaining`
- [ ] Using statement added for FluentValidation

**GraphQL Mutations Updated:**

- [ ] CreateProject validates CreateProjectDto
- [ ] UpdateProject validates UpdateProjectDto
- [ ] CreateTask validates CreateTaskDto
- [ ] UpdateTask validates UpdateTaskDto
- [ ] UpdateTaskStatus validates UpdateTaskStatusDto
- [ ] All mutations inject `IValidator<TDto>` via [Service] attribute
- [ ] All validation failures throw GraphQLException with combined error messages
- [ ] DeleteProject and DeleteTask have simple ID validation

**Error Messages:**

- [ ] All validators have custom error messages (user-friendly)
- [ ] Error messages are descriptive and actionable
- [ ] Multiple validation errors combined with semicolon separator

**Build & Compile:**

- [ ] Application project builds successfully
- [ ] API project builds successfully
- [ ] All projects build successfully
- [ ] Zero build errors or warnings

**Git Commit:**

- [ ] Changes committed with message: "feat: implement input validation with FluentValidation (Task 1.5)"
- [ ] Commit includes 3 package additions + 6 new validators + 2 modified files

---

## Implementation Notes

### Important Guidelines:

1. **Validate at the Boundary:**
   - GraphQL mutations validate input immediately
   - Services receive pre-validated DTOs
   - Domain logic assumes valid data

2. **FluentValidation Patterns:**

   ```csharp
   RuleFor(x => x.Name)
       .NotEmpty().WithMessage("...")
       .MaximumLength(200).WithMessage("...")
       .Matches(@"regex").WithMessage("...");

   RuleFor(x => x.Optional)
       .MaximumLength(1000).WithMessage("...")
       .When(x => x.Optional != null); // Conditional validation
   ```

3. **Error Handling:**

   ```csharp
   if (!validationResult.IsValid)
   {
       // Combine all errors into one message
       var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
       throw new GraphQLException(errors);
   }
   ```

4. **Security:**
   - Project name regex prevents injection attacks
   - Length limits prevent buffer overflow
   - Enum validation prevents invalid states
   - Future date validation prevents logical errors

### Watch Out For:

- ⚠️ **Don't** validate in services (validate at boundary)
- ⚠️ **Don't** forget `await` on ValidateAsync
- ⚠️ **Don't** throw generic exceptions (use GraphQLException)
- ⚠️ **Don't** forget to inject validators in mutations
- ⚠️ **Don't** skip error message customization
- ⚠️ **Don't** validate business rules here (use domain layer)

---

## Files Summary

### To Install:

**NuGet Packages (3):**

- `FluentValidation` (Application)
- `FluentValidation.DependencyInjectionExtensions` (Application)
- `FluentValidation.AspNetCore` (API)

### To Create:

**Validators (6 files):**

- `Application/Validators/CreateProjectDtoValidator.cs`
- `Application/Validators/UpdateProjectDtoValidator.cs`
- `Application/Validators/CreateTaskDtoValidator.cs`
- `Application/Validators/UpdateTaskDtoValidator.cs`
- `Application/Validators/UpdateTaskStatusDtoValidator.cs`
- `Application/Validators/CreateCommentDtoValidator.cs`

**Total New Files:** 6

### To Modify (2 files):

- `API/Program.cs` - Register validators
- `API/GraphQL/Mutation.cs` - Add validation to all mutations

---

## Time Estimate

**2 hours** broken down as:

- 0.25h installing NuGet packages
- 1h creating validators (6 files with validation rules)
- 0.25h registering validators in DI
- 0.5h updating GraphQL mutations with validation
- 0.25h testing builds and creating review request

---

## Next Steps After Completion

1. **Build:** Run `dotnet build` in solution root
2. **Test:** Try creating a project with invalid data (should get validation error)
3. **Review Request:** Create `docs/refactoring/tasks/review-1.5.md`
4. **Commit:** Git commit with proper message
5. **Notify:** Tell Architect "Task 1.5 implementation complete, ready for review"

---

## Migration Impact

**CRITICAL:** This completes Phase 1!

**What Gets Protected:**

- ✅ All DTO inputs validated before processing
- ✅ Clear error messages for users
- ✅ Security hardened (injection prevention)
- ✅ Performance improved (fail fast)

**Architecture Evolution:**

```
BEFORE Task 1.5:
GraphQL → Services → UnitOfWork → Repositories → Domain
(No input validation ❌)

AFTER Task 1.5:
GraphQL → [VALIDATION] → Services → UnitOfWork → Repositories → Domain
(Complete Clean Architecture ✅)
```

**Phase 1 Completion:**

- Task 1.1: Domain Layer ✅
- Task 1.2: Repository Pattern ✅
- Task 1.3: Unit of Work ✅
- Task 1.4: Service Layer ✅
- Task 1.5: Validation ✅ ← FINAL TASK

**After this task:**

- Architecture grade: **9/10** (from 4/10 baseline)
- Phase 1: **COMPLETE**
- Ready for Phase 2: Comprehensive Testing

---

**Ready to implement! 🎯**

**This is the FINAL task in Phase 1!**

Switch to **Developer Session** and use this specification to implement input validation.
