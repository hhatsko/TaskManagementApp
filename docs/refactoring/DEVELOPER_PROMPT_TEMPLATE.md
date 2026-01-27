# Developer Session Prompt Template

**Use this template when sending tasks to developer session via chat message.**

---

## Template Format

```
Task [NUMBER]: [TITLE]

Read complete spec:
[FULL PATH TO SPEC FILE]

**Objectives:**
[List 3-5 key objectives as bullet points]

**Deliverables:**
[List specific files/features to be created]

All implementation details and code examples in the spec file.
```

---

## Example Usage

```
Task 2.2: Comprehensive Domain Tests

Read complete spec:
C:\ze_courses\TaskManagementApp\docs\refactoring\phase-2\task-2.2-domain-tests.md

**Objectives:**
- Test all domain entities (User, Project, Task, Comment)
- Test all value objects (Email, TaskStatus, Priority)
- Test business logic and validations
- Achieve 90%+ domain layer coverage

**Deliverables:**
- Entity test files (UserTests, ProjectTests, TaskTests, CommentTests)
- Value object test files (EmailTests extended, TaskStatusTests, PriorityTests)
- All tests passing with good coverage

All implementation details and code examples in the spec file.
```

---

## Guidelines

1. **Keep it concise** - Developer reads the spec file for details
2. **No time estimates** - Not needed for AI agent
3. **Clear objectives** - What needs to be accomplished
4. **Specific deliverables** - What files/features to create
5. **Reference spec file** - Always include full path to detailed spec

---

## Notes

- This template is for **reference only**
- Do NOT create separate prompt files for each task
- Send prompts directly in chat messages to developer session
- Keep all detailed specs in task-\*.md files in phase folders
