# Two-Session Collaboration Workflow

**Purpose:** Coordinate between Architect/Lead session and Developer session for implementing improvement plan  
**Date Created:** January 27, 2026  
**Status:** Recommended approach for Phase 1-2 refactoring

---

## Overview

This document describes a multi-session collaboration pattern where:

- **Session A (Architect/Lead):** Plans tasks, reviews code, ensures quality
- **Session B (Developer):** Implements code, runs tests, commits changes

**Benefits:**

- ✅ Built-in code review process
- ✅ Separation of concerns (planning vs. implementation)
- ✅ Higher quality output
- ✅ Mimics real team workflow
- ✅ Better learning experience

---

## Session Roles

### 📋 Session A: Architect/Lead (Current Session)

**Responsibilities:**

1. **Task Planning**
   - Select next task from improvement plan
   - Create detailed specifications
   - Define acceptance criteria
   - Provide code examples

2. **Code Review**
   - Review committed changes
   - Verify acceptance criteria met
   - Check code quality
   - Provide feedback

3. **Progress Tracking**
   - Update task status
   - Track token usage
   - Monitor overall progress
   - Identify blockers

**Deliverables:**

- Task specification files (`docs/tasks/task-X.X-name.md`)
- Review feedback files (`docs/tasks/feedback-X.X.md`)
- Progress tracking updates

---

### 💻 Session B: Developer Session

**Responsibilities:**

1. **Implementation**
   - Read task specification
   - Write code according to spec
   - Follow provided examples
   - Add tests if specified

2. **Quality Checks**
   - Run linting
   - Run builds
   - Run tests
   - Fix errors

3. **Documentation**
   - Update code comments
   - Update documentation files
   - Commit with clear messages
   - Create review request

**Deliverables:**

- Code implementation
- Test coverage
- Git commits
- Review request file (`docs/tasks/review-X.X.md`)

---

## 🔄 Iteration Pattern

```
┌─────────────────────────────────────────────┐
│  STEP 1: Session A (Architect/Lead)        │
│  ─────────────────────────────────────────  │
│  Actions:                                   │
│  1. Review current state                    │
│  2. Select next task from improvement plan  │
│  3. Create detailed specification           │
│  4. Define acceptance criteria              │
│  5. Provide code examples                   │
│  6. Save to docs/tasks/task-X.X-name.md     │
│                                              │
│  Output: Task specification file            │
└─────────────────────────────────────────────┘
                    ↓
          (User switches sessions)
                    ↓
┌─────────────────────────────────────────────┐
│  STEP 2: Session B (Developer)             │
│  ─────────────────────────────────────────  │
│  Actions:                                   │
│  1. Open docs/tasks/task-X.X-name.md        │
│  2. Implement code changes                  │
│  3. Write tests (if specified)              │
│  4. Run lint/build/test                     │
│  5. Commit changes                          │
│  6. Create docs/tasks/review-X.X.md         │
│                                              │
│  Output: Code + Review request              │
└─────────────────────────────────────────────┘
                    ↓
          (User switches sessions)
                    ↓
┌─────────────────────────────────────────────┐
│  STEP 3: Session A (Code Review)           │
│  ─────────────────────────────────────────  │
│  Actions:                                   │
│  1. Read docs/tasks/review-X.X.md           │
│  2. Check acceptance criteria               │
│  3. Review code (git diff, file reads)      │
│  4. Run tests if needed                     │
│  5. Decision:                               │
│     ✅ APPROVE → Next task                  │
│     ❌ CHANGES NEEDED → Create feedback     │
│                                              │
│  Output: Approval or feedback file          │
└─────────────────────────────────────────────┘
                    ↓
              (If approved)
                    ↓
          Go to STEP 1 (next task)

              (If changes needed)
                    ↓
┌─────────────────────────────────────────────┐
│  STEP 4: Session B (Address Feedback)     │
│  ─────────────────────────────────────────  │
│  1. Read docs/tasks/feedback-X.X.md         │
│  2. Make requested changes                  │
│  3. Re-test                                 │
│  4. Commit                                  │
│  5. Update review-X.X.md                    │
│                                              │
│  Output: Updated code + review request      │
└─────────────────────────────────────────────┘
                    ↓
          Go back to STEP 3 (re-review)
```

---

## � Choosing Your Iteration Strategy

Two approaches are possible: **Task-by-Task** or **Phase-by-Phase**. Choose based on task complexity and dependencies.

### Approach 1: Task-by-Task Iteration (Recommended for Phase 1)

**Pattern:**

```
Task 1.1 → Implement → Review → Fix → ✅ Approved
Task 1.2 → Implement → Review → Fix → ✅ Approved
Task 1.3 → Implement → Review → Fix → ✅ Approved
```

**Use When:**

- ✅ Tasks have dependencies (Task 1.2 needs 1.1 complete)
- ✅ Implementing critical architecture changes
- ✅ Learning new patterns for the first time
- ✅ High-risk changes that could cascade
- ✅ Complex tasks requiring careful review

**Benefits:**

- ✅ Catch errors immediately before they compound
- ✅ Ensure foundation is solid before building on it
- ✅ Better learning with frequent feedback
- ✅ Can pivot approach if issues found early

**Drawbacks:**

- ⚠️ More session switches (higher overhead)
- ⚠️ Takes longer overall
- ⚠️ More token usage per task

**Best For:** Phase 1 (Architecture Fixes - Tasks 1.1-1.5)

**Why:** Repository pattern (1.2) needs Domain entities (1.1). Unit of Work (1.3) needs Repositories (1.2). Service layer (1.4) needs all of the above.

---

### Approach 2: Phase-by-Phase Iteration (Recommended for Phase 2)

**Pattern:**

```
Phase 1: All Tasks (1.1-1.5) → Implement all → Review all → Fix all → ✅
Phase 2: All Tasks (2.1-2.4) → Implement all → Review all → Fix all → ✅
```

**Use When:**

- ✅ Tasks are independent (tests don't depend on each other)
- ✅ Implementing similar repetitive tasks
- ✅ Experienced with the patterns already
- ✅ Time is constrained
- ✅ Lower risk of cascading failures

**Benefits:**

- ✅ Fewer session switches (less overhead)
- ✅ Faster overall completion
- ✅ More efficient token usage
- ✅ Developer can work in flow state

**Drawbacks:**

- ⚠️ Issues might not be found until many tasks complete
- ⚠️ May need to refactor multiple tasks if pattern is wrong
- ⚠️ Less frequent feedback

**Best For:** Phase 2 (Testing - Tasks 2.1-2.4)

**Why:** Writing tests for ProjectService, TaskService, UserService are independent tasks. If pattern is wrong, fixing one helps fix all others easily.

---

### Hybrid Approach (Recommended Overall)

**Strategy:**

```
Phase 1 (Critical Architecture):
  Task-by-Task → Review each → High quality foundation

Phase 2 (Testing):
  Phase-by-Phase → Review all → Efficient completion

Phase 3 (Production Features):
  Task-by-Task → Review critical items
  Phase-by-Phase → Review optional items
```

**Rationale:**

- Architecture mistakes are expensive (affect everything built on top)
- Test mistakes are cheaper (isolated to one test file)
- Balance quality with efficiency

---

## �📝 File Structure

```
docs/
├── review/                          # Original review documents
│   ├── 01_EXECUTIVE_SUMMARY.md
│   ├── 02_ARCHITECTURE_REVIEW.md
│   ├── 03_IMPROVEMENT_PLAN.md
│   ├── 04_QUICK_REFERENCE.md
│   └── 05_VISUAL_SUMMARY.md
│
├── review_fixes/                    # Implementation coordination
│   ├── TWO_SESSION_WORKFLOW.md      # This file
│   └── PROGRESS_TRACKING.md         # Token/task tracking
│
└── tasks/                           # Task-by-task coordination
    ├── task-1.1-domain-entities.md  # Task spec from Session A
    ├── review-1.1.md                # Review request from Session B
    ├── feedback-1.1.md              # Feedback from Session A (if needed)
    │
    ├── task-1.2-repositories.md
    ├── review-1.2.md
    │
    └── ... (one pair per task)
```

---

## 📋 Task Specification Template

**File:** `docs/tasks/task-X.X-name.md`  
**Created by:** Session A (Architect)  
**Used by:** Session B (Developer)

````markdown
# Task X.X: [Task Name]

## Context

- **Current State:** [What exists now]
- **Problem:** [What's wrong]
- **Goal:** [What we want to achieve]
- **Reference:** docs/review/03_IMPROVEMENT_PLAN.md lines XXX-YYY

## Dependencies

- **Requires:** Task X.Y to be completed first (if any)
- **Blocks:** Task X.Z cannot start until this is done

## What to Create

### 1. File: [Path/To/File.cs]

**Purpose:** [Why this file exists]

**Code:**

```csharp
// Exact code to implement or very close example
public class Example
{
    // ...
}
```
````

**Key Points:**

- Use factory methods
- Private setters
- Validation in domain

### 2. File: [Another/File.cs]

[Same structure as above]

## What to Modify

### File: [Existing/File.cs]

**Change:** [What to change and why]

**Old Code:**

```csharp
// Current implementation
```

**New Code:**

```csharp
// Replacement implementation
```

## Acceptance Criteria

- [ ] Criterion 1: Specific, measurable condition
- [ ] Criterion 2: Another specific condition
- [ ] Builds without errors (`dotnet build`)
- [ ] Tests pass (if tests exist)
- [ ] Linting passes (`dotnet format`)
- [ ] Committed with message: "feat: [description]"

## Implementation Notes

- **Important:** Pay attention to X
- **Watch out for:** Common mistake Y
- **Reference:** See existing pattern in Z.cs

## Time Estimate

[X hours]

## Priority

P0 (Critical) | P1 (High) | P2 (Medium) | P3 (Low)

## Files Summary

- **To Create:** X files
- **To Modify:** Y files
- **To Delete:** Z files (if any)

````

---

## 📤 Review Request Template

**File:** `docs/tasks/review-X.X.md`
**Created by:** Session B (Developer)
**Used by:** Session A (Architect)

```markdown
# Review Request: Task X.X - [Task Name]

## Implementation Summary

[Brief description of what was implemented]

## Changes Made

### Created Files:
- `Path/To/New/File.cs` - [Purpose]
- `Path/To/Another/File.cs` - [Purpose]

### Modified Files:
- `Existing/File.cs` - [What changed]

### Deleted Files:
- None (or list if any)

## Acceptance Criteria Status

- [x] Criterion 1: ✅ Met - [Evidence/explanation]
- [x] Criterion 2: ✅ Met - [Evidence/explanation]
- [x] Builds without errors
- [x] Tests pass (if applicable)
- [x] Linting passes
- [x] Committed with message: "feat: [actual message]"

## Build/Test Output

````

dotnet build
Build succeeded in X.Xs
0 Warning(s)
0 Error(s)

```

```

dotnet test
Total tests: X
Passed: X
Failed: 0

```

## Git Information

**Commit SHA:** abc123def456
**Branch:** main (or feature branch name)
**Files changed:** X files (+YYY -ZZZ lines)

## Implementation Notes

- **Decisions made:** [Any decisions during implementation]
- **Challenges:** [Any issues encountered and how resolved]
- **Questions:** [Anything unclear that needs clarification]

## Ready for Review

- [x] All acceptance criteria met
- [x] Code builds successfully
- [x] Tests pass (or N/A)
- [x] Code follows specification
- [x] Documentation updated
- [x] Ready for architect review

---

**Status:** ✅ READY FOR REVIEW | ⚠️ PARTIAL (explain) | ❌ BLOCKED (explain)
```

---

## 📬 Feedback Template

**File:** `docs/tasks/feedback-X.X.md`  
**Created by:** Session A (Architect)  
**Used by:** Session B (Developer)

````markdown
# Code Review Feedback: Task X.X - [Task Name]

## Review Status

**Overall:** ✅ APPROVED | ⚠️ MINOR CHANGES NEEDED | ❌ MAJOR CHANGES NEEDED

## Acceptance Criteria Review

- [x] Criterion 1: ✅ Met
- [ ] Criterion 2: ❌ Not met - [Explanation]
- [x] Criterion 3: ⚠️ Partially met - [Explanation]

## Code Quality Review

### ✅ What's Good

1. [Positive feedback point 1]
2. [Positive feedback point 2]

### ⚠️ Issues Found

#### Issue 1: [Title]

**Severity:** Critical | High | Medium | Low  
**Location:** `File.cs` line XX

**Problem:**

```csharp
// Current problematic code
public void BadExample() { ... }
```
````

**Solution:**

```csharp
// Suggested fix
public void GoodExample() { ... }
```

**Explanation:** [Why this is an issue and why the fix is better]

#### Issue 2: [Title]

[Same structure as Issue 1]

### 💡 Suggestions (Optional)

1. [Nice-to-have improvement]
2. [Alternative approach to consider]

## Required Actions

**Before re-review:**

- [ ] Fix Issue 1 (Critical)
- [ ] Fix Issue 2 (High)
- [ ] Address Issue 3 (Medium)

**Optional (for later):**

- [ ] Consider suggestion 1
- [ ] Consider suggestion 2

## Next Steps

1. **If APPROVED:** Proceed to Task X.Y (next task)
2. **If CHANGES NEEDED:**
   - Address required actions
   - Re-test
   - Update review-X.X.md
   - Request re-review

## Notes

[Any additional context or discussion points]

````

---

## 🎯 Practical Example

### Example: Implementing Task 1.1 (Domain Entities)

#### STEP 1: Session A Creates Spec

**File:** `docs/tasks/task-1.1-domain-entities.md`

```markdown
# Task 1.1: Implement Domain Entities

## Context
- **Current State:** TaskManagement.Domain is empty (only .csproj file)
- **Problem:** No business logic, entities in Infrastructure/Models are anemic
- **Goal:** Rich domain entities with validation and business rules
- **Reference:** docs/review/03_IMPROVEMENT_PLAN.md lines 50-100

## What to Create

### 1. File: Domain/Entities/Project.cs

```csharp
namespace TaskManagement.Domain.Entities;

public class Project
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public int OwnerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Project Create(int ownerId, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name is required");

        if (name.Length > 200)
            throw new DomainException("Project name cannot exceed 200 characters");

        return new Project
        {
            OwnerId = ownerId,
            Name = name.Trim(),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name is required");

        Name = name.Trim();
        Description = description?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnsureCanBeModifiedBy(int userId, string role)
    {
        if (OwnerId != userId && role != "Admin")
            throw new UnauthorizedAccessException("You don't have permission to modify this project");
    }

    private Project() { } // Force factory method usage
}
````

### 2. File: Domain/Exceptions/DomainException.cs

```csharp
namespace TaskManagement.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
```

## Acceptance Criteria

- [ ] Domain/Entities/Project.cs created with factory method
- [ ] All properties have private setters
- [ ] Create() validates name (required, max length)
- [ ] UpdateDetails() method exists
- [ ] EnsureCanBeModifiedBy() method exists
- [ ] DomainException class created
- [ ] Builds without errors
- [ ] Committed with: "feat: Add Project domain entity with validation"

## Time Estimate: 30 minutes

## Priority: P0 (Critical)

````

#### STEP 2: Session B Implements

Developer implements the code exactly as specified, then creates:

**File:** `docs/tasks/review-1.1.md`

```markdown
# Review Request: Task 1.1 - Domain Entities

## Implementation Summary
Created rich Project domain entity with factory method and business logic methods.

## Changes Made

### Created Files:
- `Domain/Entities/Project.cs` - Rich domain model with validation
- `Domain/Exceptions/DomainException.cs` - Base exception for domain errors

## Acceptance Criteria Status

- [x] Domain/Entities/Project.cs created with factory method ✅
- [x] All properties have private setters ✅
- [x] Create() validates name ✅ (required + max 200 chars)
- [x] UpdateDetails() method exists ✅
- [x] EnsureCanBeModifiedBy() method exists ✅
- [x] DomainException class created ✅
- [x] Builds without errors ✅
- [x] Committed with: "feat: Add Project domain entity with validation" ✅

## Build Output

````

dotnet build
Build succeeded in 1.8s
0 Warning(s)
0 Error(s)

```

## Git Information
**Commit SHA:** a1b2c3d4
**Files changed:** 2 files (+47 -0)

## Ready for Review
- [x] All acceptance criteria met
- [x] Code builds successfully
- [x] Code follows specification

**Status:** ✅ READY FOR REVIEW
```

#### STEP 3: Session A Reviews

Architect reviews the code and either:

**Option A - Approved:**

```markdown
# Review: Task 1.1 - APPROVED ✅

All acceptance criteria met. Code quality excellent.
Proceed to Task 1.2 (Repository Interfaces).
```

**Option B - Changes Needed:**

````markdown
# Code Review Feedback: Task 1.1

## Review Status: ⚠️ MINOR CHANGES NEEDED

## Issues Found

### Issue 1: Missing null check in EnsureCanBeModifiedBy

**Severity:** Medium
**Location:** Project.cs line 42

**Problem:**
Role comparison doesn't handle null role.

**Solution:**

```csharp
public void EnsureCanBeModifiedBy(int userId, string? role)
{
    if (OwnerId != userId && role != "Admin")
        throw new UnauthorizedProjectAccessException(...);
}
```
````

Change to:

```csharp
public void EnsureCanBeModifiedBy(int userId, string? role)
{
    if (OwnerId != userId && (role == null || role != "Admin"))
        throw new UnauthorizedProjectAccessException(...);
}
```

## Required Actions

- [ ] Fix null role handling
- [ ] Re-test
- [ ] Update review-1.1.md

````

---

## 📊 Progress Tracking

Track progress in `docs/review_fixes/PROGRESS_TRACKING.md`:

```markdown
# Progress Tracking

## Token Usage
- **Starting Balance:** 926,000 tokens
- **Session A (Architect) Used:** XX,XXX tokens
- **Session B (Developer) Used:** YY,YYY tokens
- **Total Used:** ZZ,ZZZ tokens
- **Remaining:** ~WWW,WWW tokens

## Task Status

| Task | Status | Session A Tokens | Session B Tokens | Total Time |
|------|--------|------------------|------------------|------------|
| 1.1  | ✅ Complete | 5,000 | 8,000 | 1.5h |
| 1.2  | 🔄 In Progress | 6,000 | - | 0.5h |
| 1.3  | ⏳ Pending | - | - | - |

## Phase Status

- **Phase 1 (Architecture):** 2/5 tasks complete (40%)
- **Phase 2 (Testing):** 0/4 tasks complete (0%)
````

---

## 🚀 Getting Started

### For Session A (Architect/Lead):

1. **Initial Setup:**

   ```powershell
   mkdir C:\ze_courses\docs\tasks
   ```

2. **Select First Task:**
   - Review `docs/review/03_IMPROVEMENT_PLAN.md`
   - Choose Task 1.1 (Domain Entities)

3. **Create Task Spec:**
   - Copy template above
   - Fill in all sections
   - Save to `docs/tasks/task-1.1-domain-entities.md`
   - Include detailed code examples

4. **Handoff to Developer:**
   - Tell user: "Task spec ready at docs/tasks/task-1.1-domain-entities.md"
   - User switches to Session B

### For Session B (Developer):

1. **Read Task Spec:**

   ```powershell
   cat docs/tasks/task-1.1-domain-entities.md
   ```

2. **Implement:**
   - Create files as specified
   - Follow code examples exactly
   - Run builds/tests

3. **Create Review Request:**
   - Copy template above
   - Fill in all sections
   - Save to `docs/tasks/review-1.1.md`

4. **Handoff to Architect:**
   - Commit changes
   - Tell user: "Review request ready at docs/tasks/review-1.1.md"
   - User switches to Session A

---

## ⚡ Quick Tips

### For Effective Task Specs (Session A):

- ✅ Include complete code examples
- ✅ Be very specific about file paths
- ✅ Provide clear acceptance criteria
- ✅ Explain WHY, not just WHAT
- ❌ Don't be vague ("implement repository pattern")
- ❌ Don't skip error handling examples

### For Effective Implementation (Session B):

- ✅ Follow spec exactly
- ✅ Test before creating review request
- ✅ Document any deviations and why
- ✅ Ask questions if spec is unclear (update review request)
- ❌ Don't improvise without documenting
- ❌ Don't skip acceptance criteria checks

### For Effective Reviews (Session A):

- ✅ Check every acceptance criterion
- ✅ Actually read the code changes
- ✅ Provide specific, actionable feedback
- ✅ Include code examples in feedback
- ❌ Don't rubber-stamp without review
- ❌ Don't give vague feedback

---

## 🎓 Learning Benefits

This workflow teaches:

1. **Architecture Skills:** Session A explains WHY decisions are made
2. **Implementation Skills:** Session B learns HOW to implement patterns
3. **Code Review:** Both sessions practice giving/receiving feedback
4. **Communication:** Clear specifications and documentation
5. **Quality:** Built-in review catches issues early

---

## 🎯 Quick Decision Guide

**"Should I use this workflow?"**

| Your Situation                      | Recommendation                           |
| ----------------------------------- | ---------------------------------------- |
| Implementing Phase 1 (Architecture) | ✅ YES - Use task-by-task                |
| Implementing Phase 2 (Testing)      | ⚠️ MAYBE - Use phase-by-phase            |
| Simple changes (config, docs)       | ❌ NO - Too much overhead                |
| Learning new patterns               | ✅ YES - Great for learning              |
| Time is critical                    | ⚠️ MAYBE - Use phase-by-phase            |
| Need portfolio quality              | ✅ YES - Built-in review ensures quality |

---

## 🚨 Common Pitfalls

### ❌ What NOT to Do

1. **Don't skip acceptance criteria** - They exist for a reason
2. **Don't improvise without documenting** - Update task spec if deviating
3. **Don't rubber-stamp reviews** - Actually check the code
4. **Don't batch unrelated tasks** - Keep tasks focused
5. **Don't forget to commit** - Version control is essential
6. **Don't skip testing** - Build and test before review request

### ✅ Best Practices

1. **Be specific in task specs** - Include code examples
2. **Test before requesting review** - Don't waste reviewer time
3. **Document decisions** - Explain why you chose an approach
4. **Ask questions early** - Don't guess if spec is unclear
5. **Use git commits** - One commit per task minimum
6. **Track token usage** - Stay within budget

---

## 📌 Summary

**When to use:** Complex refactoring (Phase 1-2 of improvement plan)  
**Pattern:** Architect specs → Developer implements → Architect reviews → Repeat  
**Iteration:** Task-by-task for Phase 1, Phase-by-phase for Phase 2  
**Files:** Task specs, Review requests, Feedback (all in docs/tasks/)  
**Benefit:** Higher quality code with built-in review process  
**Cost:** Slightly more time, but better learning and fewer mistakes

**Ready to start?** Session A creates first task spec, Session B implements it!
