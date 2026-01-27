# Task 2.3: Service Layer Tests

**Phase:** 2 - Testing Infrastructure  
**Priority:** P1 (High)  
**Dependencies:** Task 2.2 (Domain Tests Complete)  
**Estimated Effort:** 4 hours

---

## Objective

Write comprehensive unit tests for all application services (AuthService, ProjectService, TaskService) to ensure business logic correctness, authorization, and achieve 80%+ application layer coverage.

---

## Scope

### In Scope

- **AuthService Tests:**
  - Login with valid/invalid credentials
  - Register new user
  - Password hashing verification
  - Token generation (if applicable)
  - Validation errors

- **ProjectService Tests:**
  - Create project
  - Update project
  - Get project by ID
  - Get user projects
  - Authorization (owner/member checks)
  - Add/remove members
  - Validation errors

- **TaskService Tests:**
  - Create task
  - Update task
  - Update task status
  - Assign/unassign task
  - Update priority
  - Get task by ID
  - Get project tasks
  - Authorization checks
  - Validation errors

- **Service Base Functionality:**
  - Unit of Work usage
  - Repository mocking
  - Exception handling
  - Validation with FluentValidation

### Out of Scope

- Domain entity tests (Task 2.2 - complete)
- Integration tests with database (Task 2.4)
- GraphQL layer tests (Task 2.4)
- Frontend tests

---

## Current Coverage Status

From actual measurements:

- **Application Layer**: 4.3% coverage
- **Target**: 80%+ coverage after Task 2.3

Services to test:

- AuthService: 50% → 95%+
- ProjectService: 0% → 80%+
- TaskService: 0% → 80%+

---

## Implementation Requirements

### 1. AuthService Tests

**File:** `TaskManagement.Application.Tests/Services/AuthServiceTests.cs`

**Extend existing smoke tests with:**

```csharp
// Registration Tests
- Register_ShouldSucceed_WhenValidData
- Register_ShouldHashPassword_WhenCreatingUser
- Register_ShouldThrowException_WhenEmailAlreadyExists
- Register_ShouldThrowException_WhenValidationFails
- Register_ShouldSaveUser_WhenSuccessful

// Login Tests (extend existing)
- Login_ShouldReturnUser_WhenCredentialsValid (exists)
- Login_ShouldReturnNull_WhenCredentialsInvalid (exists)
- Login_ShouldReturnNull_WhenUserNotFound
- Login_ShouldReturnNull_WhenPasswordIncorrect
- Login_ShouldVerifyPasswordHash_WhenLoggingIn

// Edge Cases
- Login_ShouldThrowException_WhenEmailInvalid
- Register_ShouldThrowException_WhenPasswordTooShort
- Register_ShouldCreateUserRole_WhenNoRoleSpecified
- Register_ShouldCreateAdminRole_WhenRoleSpecified
```

**Example Test:**

```csharp
[Fact]
public async Task Register_ShouldSucceed_WhenValidData()
{
    // Arrange
    var registerDto = new RegisterDto
    {
        Email = "newuser@example.com",
        Password = "password123",
        FirstName = "John",
        LastName = "Doe"
    };

    _mockUnitOfWork.Users
        .Setup(r => r.GetByEmailAsync(registerDto.Email))
        .ReturnsAsync((User)null); // Email doesn't exist

    // Act
    var result = await _authService.RegisterAsync(registerDto);

    // Assert
    result.Should().NotBeNull();
    result.Email.Should().Be(registerDto.Email);
    result.FirstName.Should().Be(registerDto.FirstName);
    result.LastName.Should().Be(registerDto.LastName);

    _mockUnitOfWork.Users.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
}

[Fact]
public async Task Register_ShouldHashPassword_WhenCreatingUser()
{
    // Arrange
    var registerDto = new RegisterDto
    {
        Email = "test@example.com",
        Password = "plainpassword",
        FirstName = "Test",
        LastName = "User"
    };

    User capturedUser = null;
    _mockUnitOfWork.Users
        .Setup(r => r.AddAsync(It.IsAny<User>()))
        .Callback<User>(u => capturedUser = u);

    // Act
    await _authService.RegisterAsync(registerDto);

    // Assert
    capturedUser.Should().NotBeNull();
    capturedUser.PasswordHash.Should().NotBe(registerDto.Password);
    capturedUser.PasswordHash.Should().NotBeNullOrEmpty();
    // Verify BCrypt hash
    BCrypt.Net.BCrypt.Verify(registerDto.Password, capturedUser.PasswordHash).Should().BeTrue();
}

[Fact]
public async Task Register_ShouldThrowException_WhenEmailAlreadyExists()
{
    // Arrange
    var existingUser = User.Create("test@example.com", "hash", "John", "Doe");
    var registerDto = new RegisterDto
    {
        Email = "test@example.com",
        Password = "password",
        FirstName = "Jane",
        LastName = "Doe"
    };

    _mockUnitOfWork.Users
        .Setup(r => r.GetByEmailAsync(registerDto.Email))
        .ReturnsAsync(existingUser);

    // Act
    var act = async () => await _authService.RegisterAsync(registerDto);

    // Assert
    await act.Should().ThrowAsync<DomainException>()
        .WithMessage("*already exists*");
}
```

---

### 2. ProjectService Tests

**File:** `TaskManagement.Application.Tests/Services/ProjectServiceTests.cs`

**Test Coverage:**

```csharp
// Create Tests
- CreateAsync_ShouldSucceed_WhenValidData
- CreateAsync_ShouldSetCurrentUserAsOwner
- CreateAsync_ShouldSaveProject_WhenSuccessful
- CreateAsync_ShouldThrowException_WhenValidationFails
- CreateAsync_ShouldReturnProjectResponse_WhenSuccessful

// Update Tests
- UpdateAsync_ShouldSucceed_WhenUserIsOwner
- UpdateAsync_ShouldThrowException_WhenUserNotOwner
- UpdateAsync_ShouldThrowException_WhenProjectNotFound
- UpdateAsync_ShouldThrowException_WhenValidationFails
- UpdateAsync_ShouldUpdateTimestamp_WhenSuccessful

// Get Tests
- GetByIdAsync_ShouldReturnProject_WhenExists
- GetByIdAsync_ShouldReturnNull_WhenNotFound
- GetUserProjectsAsync_ShouldReturnUserProjects
- GetUserProjectsAsync_ShouldReturnEmpty_WhenNoProjects

// Member Management Tests
- AddMemberAsync_ShouldSucceed_WhenUserIsOwner
- AddMemberAsync_ShouldThrowException_WhenUserNotOwner
- AddMemberAsync_ShouldThrowException_WhenMemberAlreadyExists
- RemoveMemberAsync_ShouldSucceed_WhenUserIsOwner
- RemoveMemberAsync_ShouldThrowException_WhenUserNotOwner

// Authorization Tests
- VerifyUserCanModify_WhenOwner
- VerifyUserCanModify_WhenMember
- ThrowException_WhenUserNotAuthorized
```

**Example Test:**

```csharp
public class ProjectServiceTests : TestBase
{
    private readonly ProjectService _projectService;

    public ProjectServiceTests()
    {
        _projectService = new ProjectService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenValidData()
    {
        // Arrange
        var userId = 1;
        var createDto = new CreateProjectDto
        {
            Name = "Test Project",
            Description = "Test Description"
        };

        // Act
        var result = await _projectService.CreateAsync(createDto, userId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(createDto.Name);
        result.Description.Should().Be(createDto.Description);
        result.OwnerId.Should().Be(userId);

        _mockUnitOfWork.Projects.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldSucceed_WhenUserIsOwner()
    {
        // Arrange
        var userId = 1;
        var project = Project.Create(userId, "Old Name", "Old Description");
        project.GetType().GetProperty("Id")?.SetValue(project, 1);

        var updateDto = new UpdateProjectDto
        {
            Name = "New Name",
            Description = "New Description"
        };

        _mockUnitOfWork.Projects
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        // Act
        var result = await _projectService.UpdateAsync(1, updateDto, userId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(updateDto.Name);
        result.Description.Should().Be(updateDto.Description);

        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenUserNotOwner()
    {
        // Arrange
        var ownerId = 1;
        var otherUserId = 2;
        var project = Project.Create(ownerId, "Project", "Description");
        project.GetType().GetProperty("Id")?.SetValue(project, 1);

        var updateDto = new UpdateProjectDto
        {
            Name = "Updated Name",
            Description = "Updated Description"
        };

        _mockUnitOfWork.Projects
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        // Act
        var act = async () => await _projectService.UpdateAsync(1, updateDto, otherUserId);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
```

---

### 3. TaskService Tests

**File:** `TaskManagement.Application.Tests/Services/TaskServiceTests.cs`

**Test Coverage:**

```csharp
// Create Tests
- CreateAsync_ShouldSucceed_WhenValidData
- CreateAsync_ShouldSetDefaultStatus_WhenNotProvided
- CreateAsync_ShouldThrowException_WhenProjectNotFound
- CreateAsync_ShouldThrowException_WhenUserNotAuthorized
- CreateAsync_ShouldThrowException_WhenValidationFails

// Update Tests
- UpdateAsync_ShouldSucceed_WhenUserAuthorized
- UpdateAsync_ShouldUpdateTitle_WhenProvided
- UpdateAsync_ShouldUpdateDescription_WhenProvided
- UpdateAsync_ShouldUpdatePriority_WhenProvided
- UpdateAsync_ShouldUpdateDueDate_WhenProvided
- UpdateAsync_ShouldThrowException_WhenTaskNotFound
- UpdateAsync_ShouldThrowException_WhenUserNotAuthorized
- UpdateAsync_ShouldThrowException_WhenValidationFails

// Status Update Tests
- UpdateStatusAsync_ShouldSucceed_WhenValidTransition
- UpdateStatusAsync_ShouldThrowException_WhenInvalidTransition
- UpdateStatusAsync_ShouldThrowException_WhenTaskNotFound
- UpdateStatusAsync_ShouldThrowException_WhenUserNotAuthorized
- UpdateStatusAsync_ShouldSetCompletedDate_WhenDone
- UpdateStatusAsync_ShouldClearCompletedDate_WhenReopened

// Assignment Tests
- AssignAsync_ShouldSucceed_WhenUserAuthorized
- AssignAsync_ShouldThrowException_WhenUserNotFound
- AssignAsync_ShouldThrowException_WhenNotAuthorized
- UnassignAsync_ShouldSucceed_WhenUserAuthorized
- UnassignAsync_ShouldThrowException_WhenNotAuthorized

// Get Tests
- GetByIdAsync_ShouldReturnTask_WhenExists
- GetByIdAsync_ShouldReturnNull_WhenNotFound
- GetProjectTasksAsync_ShouldReturnTasks_WhenExist
- GetProjectTasksAsync_ShouldReturnEmpty_WhenNoTasks
- GetProjectTasksAsync_ShouldThrowException_WhenProjectNotFound

// Authorization Tests
- VerifyUserCanModifyTask_WhenOwner
- VerifyUserCanModifyTask_WhenMember
- VerifyUserCanModifyTask_WhenAssignee
- ThrowException_WhenUserNotAuthorized
```

**Example Test:**

```csharp
public class TaskServiceTests : TestBase
{
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _taskService = new TaskService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenValidData()
    {
        // Arrange
        var userId = 1;
        var projectId = 1;
        var project = Project.Create(userId, "Project", "Description");

        var createDto = new CreateTaskDto
        {
            ProjectId = projectId,
            Title = "Test Task",
            Description = "Test Description",
            Priority = Priority.High,
            AssignedToId = userId,
            DueDate = DateTime.UtcNow.AddDays(7)
        };

        _mockUnitOfWork.Projects
            .Setup(r => r.GetByIdAsync(projectId))
            .ReturnsAsync(project);

        // Act
        var result = await _taskService.CreateAsync(createDto, userId);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(createDto.Title);
        result.Description.Should().Be(createDto.Description);
        result.Priority.Should().Be(createDto.Priority);
        result.Status.Should().Be(TaskStatus.Todo);

        _mockUnitOfWork.Tasks.Verify(r => r.AddAsync(It.IsAny<DomainTask>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldSucceed_WhenValidTransition()
    {
        // Arrange
        var userId = 1;
        var project = Project.Create(userId, "Project", "Description");
        var task = DomainTask.Create(1, "Task", "Description", Priority.Medium, userId, null);
        task.GetType().GetProperty("Id")?.SetValue(task, 1);

        var updateDto = new UpdateTaskStatusDto
        {
            Status = TaskStatus.InProgress
        };

        _mockUnitOfWork.Tasks
            .Setup(r => r.GetByIdWithProjectAsync(1))
            .ReturnsAsync(task);

        _mockUnitOfWork.Projects
            .Setup(r => r.GetByIdAsync(task.ProjectId))
            .ReturnsAsync(project);

        // Act
        var result = await _taskService.UpdateStatusAsync(1, updateDto, userId);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(TaskStatus.InProgress);

        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenUserNotAuthorized()
    {
        // Arrange
        var ownerId = 1;
        var unauthorizedUserId = 2;
        var project = Project.Create(ownerId, "Project", "Description");

        var createDto = new CreateTaskDto
        {
            ProjectId = 1,
            Title = "Task",
            Description = "Description",
            Priority = Priority.Low
        };

        _mockUnitOfWork.Projects
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        // Act
        var act = async () => await _taskService.CreateAsync(createDto, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        _mockUnitOfWork.Tasks.Verify(r => r.AddAsync(It.IsAny<DomainTask>()), Times.Never);
    }
}
```

---

## Testing Patterns & Best Practices

### Mock Setup Pattern

```csharp
// Setup repository to return data
_mockUnitOfWork.Projects
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(project);

// Setup repository to return null (not found)
_mockUnitOfWork.Users
    .Setup(r => r.GetByEmailAsync("notfound@example.com"))
    .ReturnsAsync((User)null);

// Verify method was called
_mockUnitOfWork.Projects.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once);
_mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);

// Verify method was NOT called
_mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
```

### Callback Pattern (Capture Arguments)

```csharp
User capturedUser = null;
_mockUnitOfWork.Users
    .Setup(r => r.AddAsync(It.IsAny<User>()))
    .Callback<User>(u => capturedUser = u);

await _authService.RegisterAsync(registerDto);

capturedUser.Should().NotBeNull();
capturedUser.Email.Should().Be(registerDto.Email);
```

### Exception Testing Pattern

```csharp
// Arrange - Setup conditions that should throw
var act = async () => await _service.MethodAsync(invalidData);

// Assert - Verify exception is thrown
await act.Should().ThrowAsync<DomainException>()
    .WithMessage("*expected message*");
```

### Authorization Testing Pattern

```csharp
// Test 1: Owner can modify
[Fact]
public async Task Update_ShouldSucceed_WhenUserIsOwner()
{
    var project = Project.Create(userId, "Name", "Desc");
    // ... test owner can update
}

// Test 2: Non-owner cannot modify
[Fact]
public async Task Update_ShouldThrowException_WhenUserNotOwner()
{
    var project = Project.Create(ownerId, "Name", "Desc");
    var act = async () => await _service.UpdateAsync(id, dto, otherUserId);
    await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
}
```

---

## Acceptance Criteria

### Functional Requirements

- ✅ All AuthService methods tested (login, register, password hashing)
- ✅ All ProjectService methods tested (CRUD, members, authorization)
- ✅ All TaskService methods tested (CRUD, status, assignments, authorization)
- ✅ All validation scenarios tested
- ✅ All authorization scenarios tested
- ✅ All exception scenarios tested
- ✅ Repository mocking used correctly
- ✅ Unit of Work SaveChanges verified

### Technical Requirements

- ✅ All tests pass (`dotnet test`)
- ✅ No build warnings
- ✅ Tests follow AAA pattern
- ✅ Tests use FluentAssertions
- ✅ Moq used for mocking
- ✅ Test names follow convention
- ✅ At least 80% application layer code coverage
- ✅ Each test is independent and isolated

### Code Quality Requirements

- ✅ MockUnitOfWork from TestBase used
- ✅ Proper setup/teardown (if needed)
- ✅ Clear and descriptive test names
- ✅ One logical assertion per test (mostly)
- ✅ Tests are fast (no database, no I/O)
- ✅ Verification of repository calls

---

## File Structure

```
TaskManagement.Application.Tests/
├── Services/
│   ├── AuthServiceTests.cs        (15-20 tests, extend existing)
│   ├── ProjectServiceTests.cs     (25-30 tests, new)
│   └── TaskServiceTests.cs        (30-35 tests, new)
└── TestBase.cs                    (existing, with MockUnitOfWork)
```

**Expected Total**: 70-85 new tests (+ 3 existing = 73-88 total)

---

## Implementation Steps

### Step 1: Extend AuthServiceTests (30 min)

1. Add registration tests (success, validation, duplicate email)
2. Add password hashing tests
3. Extend login tests with edge cases
4. Add role assignment tests

### Step 2: Create ProjectServiceTests (1h)

1. Create test file with CRUD tests
2. Add member management tests
3. Add authorization tests
4. Add validation and error tests

### Step 3: Create TaskServiceTests (1.5h)

1. Create test file with CRUD tests
2. Add status transition tests
3. Add assignment tests
4. Add authorization tests
5. Add validation and error tests

### Step 4: Run Tests & Fix Issues (30 min)

1. Run `dotnet test` from solution directory
2. Fix any failing tests
3. Ensure all tests are green
4. Verify code coverage

### Step 5: Verify Coverage (30 min)

1. Run coverage analysis
2. Identify uncovered code paths
3. Add tests for uncovered scenarios
4. Achieve 80%+ application layer coverage

---

## Common Pitfalls to Avoid

### ❌ Don't: Forget to Setup Mocks

```csharp
// Bad - will throw NullReferenceException
var result = await _service.GetByIdAsync(1);

// Good - setup mock to return data
_mockUnitOfWork.Projects
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(project);
var result = await _service.GetByIdAsync(1);
```

### ❌ Don't: Test Multiple Scenarios in One Test

```csharp
// Bad - testing multiple things
[Fact]
public async Task Service_ShouldWork()
{
    await _service.CreateAsync(dto, userId);
    await _service.UpdateAsync(id, updateDto, userId);
    await _service.DeleteAsync(id, userId);
    // Too much in one test!
}

// Good - separate tests
[Fact]
public async Task CreateAsync_ShouldSucceed() { ... }

[Fact]
public async Task UpdateAsync_ShouldSucceed() { ... }

[Fact]
public async Task DeleteAsync_ShouldSucceed() { ... }
```

### ❌ Don't: Forget to Verify SaveChanges

```csharp
// Bad - not verifying persistence
await _service.CreateAsync(dto, userId);
result.Should().NotBeNull();

// Good - verify SaveChanges called
await _service.CreateAsync(dto, userId);
_mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
```

### ❌ Don't: Use Real Database

```csharp
// Bad - using real DbContext
var context = new TaskManagementDbContext(options);
var service = new ProjectService(new UnitOfWork(context));

// Good - using mocks
var service = new ProjectService(_mockUnitOfWork.Object);
```

---

## Deliverables Checklist

- [ ] `Services/AuthServiceTests.cs` (15-20 tests total, extend existing)
- [ ] `Services/ProjectServiceTests.cs` (25-30 tests)
- [ ] `Services/TaskServiceTests.cs` (30-35 tests)
- [ ] All tests passing (`dotnet test`)
- [ ] 80%+ application layer coverage
- [ ] No build warnings
- [ ] Code follows testing best practices
- [ ] All authorization scenarios tested
- [ ] All validation scenarios tested

---

## Success Metrics

- **Test Count**: 70-85 new tests (73-88 total with existing)
- **Pass Rate**: 100% (all tests passing)
- **Coverage**: 80%+ application layer (from 4.3%)
- **Build**: Clean (0 errors, 0 warnings)
- **Quality**: AAA pattern, FluentAssertions, Moq, clear naming

---

## Notes

- Focus on **service business logic** and **authorization** tests
- Don't test FluentValidation validators (they're framework code)
- Keep tests **fast** (no database, no I/O)
- Use **Moq** for all dependencies
- Verify **SaveChanges** is called when data changes
- Verify **SaveChanges** is NOT called when errors occur
- Test both **happy paths** and **error scenarios**
- Pay special attention to **authorization** - this is critical!

---

## Review Criteria

When submitting for review, ensure:

1. All tests pass
2. Code coverage report shows 80%+ application coverage
3. All deliverables complete
4. Tests follow best practices
5. No build warnings
6. Test names are descriptive and consistent
7. Authorization scenarios thoroughly tested
8. Validation scenarios thoroughly tested
