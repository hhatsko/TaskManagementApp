# Developer Session Prompt - Task 1.4

**Copy and paste this entire prompt into your DEVELOPER session:**

---

## Task Overview

Implement **Task 1.4: Application Service Layer** - this is the LARGEST and MOST CRITICAL task in Phase 1 of the refactoring project.

## Your Mission

Create a new Application layer that extracts business logic from GraphQL mutations, uses the Unit of Work and Repository patterns we implemented in Tasks 1.1-1.3, and completes the Clean Architecture transformation.

## Specification

Read the complete specification here:
**`C:\ze_courses\TaskManagementApp\docs\refactoring\tasks\task-1.4-service-layer.md`**

This specification contains:

- ✅ Complete architecture overview
- ✅ Step-by-step implementation plan
- ✅ All code examples (verbatim, ready to use)
- ✅ 10 files to create + 3 files to modify
- ✅ Acceptance criteria (29 checkboxes)
- ✅ Implementation notes and warnings

## What You Will Build

### New Application Project:

1. Create `TaskManagement.Application` project (.NET 10)
2. Add project references (Domain, API)
3. Delete `Class1.cs`

### 6 DTOs (Data Transfer Objects):

- `CreateProjectDto.cs`
- `UpdateProjectDto.cs`
- `CreateTaskDto.cs`
- `UpdateTaskDto.cs`
- `UpdateTaskStatusDto.cs`
- `CreateCommentDto.cs`

### 2 Service Interfaces:

- `IProjectService.cs` (5 methods)
- `ITaskService.cs` (7 methods)

### 2 Service Implementations:

- `ProjectService.cs` (uses IUnitOfWork, implements business logic)
- `TaskService.cs` (uses IUnitOfWork, implements business logic)

### Refactor GraphQL Layer:

- Modify `Program.cs` (register services in DI)
- Refactor `Mutation.cs` (remove DbContext, use services)
- Refactor `Query.cs` (remove DbContext, use services)

## Key Principles

1. **Services contain business logic, GraphQL is thin presentation layer**
2. **Use domain factory methods:** `Project.Create()`, `Task.Create()`
3. **Use domain business methods:** `UpdateDetails()`, `TransitionTo()`, `AssignTo()`
4. **Use Unit of Work:** `await _unitOfWork.SaveChangesAsync()`
5. **DTOs for input, Domain Entities for business logic**

## Architecture Transformation

**BEFORE (Current - Bad):**

```
GraphQL Mutation → DbContext
(Everything in GraphQL layer ❌)
```

**AFTER (Target - Good):**

```
GraphQL → Services → UnitOfWork → Repositories → Domain → DbContext
(Clean Architecture ✅)
```

## Time Estimate

**5 hours** - but based on your previous performance (39% faster than estimates), you'll likely complete this in **3-4 hours**.

## Implementation Steps

Follow the specification EXACTLY:

1. **Step 1:** Create Application project (terminal commands provided)
2. **Step 2:** Create 6 DTOs (complete code provided)
3. **Step 3:** Create 2 service interfaces (complete code provided)
4. **Step 4:** Create 2 service implementations (complete code provided)
5. **Step 5:** Register services in DI (code snippet provided)
6. **Step 6:** Refactor GraphQL Mutations (complete code provided)
7. **Step 7:** Refactor GraphQL Query (complete code provided)

## Success Criteria

When you're done:

- ✅ Application project created and referenced
- ✅ 10 new files created (6 DTOs, 2 interfaces, 2 implementations)
- ✅ 3 files modified (Program.cs, Mutation.cs, Query.cs)
- ✅ All builds successful (zero errors)
- ✅ GraphQL layer no longer injects DbContext
- ✅ Services use IUnitOfWork for all data operations

## Deliverables

After implementation, create review request:
**`C:\ze_courses\TaskManagementApp\docs\refactoring\tasks\review-1.4.md`**

Use this template:

```markdown
# Task 1.4 Implementation - Review Request

**Implementer:** Developer Session (Copilot)  
**Date:** [Current Date]  
**Time Spent:** [Actual hours]  
**Estimated:** 5 hours

## Summary

Implemented Application Service Layer:

- Created TaskManagement.Application project
- Created 6 DTOs for input validation
- Created 2 service interfaces (IProjectService, ITaskService)
- Created 2 service implementations with business logic
- Refactored ALL GraphQL mutations to use services
- Registered services in DI container
- Removed all DbContext injections from GraphQL layer

## Changes Made

### New Project:

- TaskManagement.Application (10 files)

### Files Created (10):

1. Application/DTOs/CreateProjectDto.cs
2. Application/DTOs/UpdateProjectDto.cs
3. Application/DTOs/CreateTaskDto.cs
4. Application/DTOs/UpdateTaskDto.cs
5. Application/DTOs/UpdateTaskStatusDto.cs
6. Application/DTOs/CreateCommentDto.cs
7. Application/Interfaces/IProjectService.cs
8. Application/Interfaces/ITaskService.cs
9. Application/Services/ProjectService.cs
10. Application/Services/TaskService.cs

### Files Modified (3):

1. API/Program.cs - Added service registrations
2. API/GraphQL/Mutation.cs - Refactored to use services
3. API/GraphQL/Query.cs - Refactored to use services

## Build Results
```

[Paste dotnet build output here]

```

## Testing

Tested one mutation manually:
```

[Describe what you tested and result]

```

## Notes

[Any challenges, decisions, or observations]

## Acceptance Criteria

[Copy 29 checkboxes from specification and mark completed]

## Git Commit

```

[Paste git commit hash and message]

```

## Ready for Review

Architect: Please review Task 1.4 implementation.
```

## Then Commit Everything

```powershell
cd C:\ze_courses\TaskManagementApp
git add .
git commit -m "feat: implement application service layer (Task 1.4)

- Created TaskManagement.Application project
- Implemented 6 DTOs for input validation
- Implemented 2 service interfaces (IProjectService, ITaskService)
- Implemented 2 service implementations (ProjectService, TaskService)
- Refactored GraphQL mutations to use services
- Refactored GraphQL queries to use services
- Registered services in DI container
- Removed all DbContext injections from GraphQL layer

Architecture transformation complete:
GraphQL → Services → UnitOfWork → Repositories → Domain

Files: 10 created, 3 modified, 1 deleted
Time: [X]h (estimated 5h)
Phase 1: 80% complete (4/5 tasks)"
```

## Important Warnings

⚠️ **Follow the specification code EXACTLY** - it's production-ready
⚠️ **Don't skip steps** - each builds on the previous
⚠️ **Build after each major step** - catch errors early
⚠️ **Watch namespace collisions** - use fully qualified types where needed
⚠️ **GraphQL is THIN** - all business logic goes in Services
⚠️ **Services use IUnitOfWork** - not individual repositories

## Questions?

If anything is unclear, refer back to:

- Specification: `task-1.4-service-layer.md` (complete details)
- Previous tasks: `review-1.1-approval.md`, `review-1.2-approval.md`, `review-1.3-approval.md` (patterns)
- Progress tracker: `PROGRESS.md` (overall status)

---

**Good luck! This is the most important task - it connects everything! 🚀**

---

## After Completion

Notify Architect session:
"Task 1.4 implementation complete. Review request created at `docs/refactoring/tasks/review-1.4.md`. Ready for review."
