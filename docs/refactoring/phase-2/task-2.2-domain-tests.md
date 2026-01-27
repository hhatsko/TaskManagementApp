# Task 2.2: Comprehensive Domain Tests

**Phase:** 2 - Testing Infrastructure  
**Priority:** P1 (High)  
**Dependencies:** Task 2.1 (Testing Infrastructure Setup)  
**Estimated Effort:** 4 hours

---

## Objective

Write comprehensive unit tests for all domain entities and value objects to ensure business logic correctness and achieve 90%+ domain layer coverage.

---

## Scope

### In Scope

- **Entity Tests:**
  - `User` entity (factory methods, business logic, validation)
  - `Project` entity (factory methods, business logic, validation)
  - `Task` entity (factory methods, business logic, validation)
  - `Comment` entity (factory methods, business logic, validation)
  - `ActivityLog` entity (factory methods, business logic, validation)

- **Value Object Tests:**
  - `Email` value object (extend existing smoke tests)
  - `TaskStatus` enum validation
  - `Priority` enum validation

- **Test Coverage:**
  - Factory method validation
  - Business rule enforcement
  - State transitions
  - Edge cases and boundary conditions
  - Exception scenarios
  - Invalid input handling

### Out of Scope

- Service layer tests (Task 2.3)
- Integration tests (Task 2.4)
- Repository tests (covered in integration tests)
- GraphQL tests (covered in integration tests)

---

## Implementation Requirements

### 1. User Entity Tests

**File:** `TaskManagement.Domain.Tests/Entities/UserTests.cs`

**Test Coverage:**

```csharp
// Factory Method Tests
- Create_ShouldSucceed_WhenValidData
- Create_ShouldThrowException_WhenUsernameEmpty
- Create_ShouldThrowException_WhenUsernameNull
- Create_ShouldThrowException_WhenPasswordEmpty
- Create_ShouldThrowException_WhenPasswordNull
- Create_ShouldThrowException_WhenFullNameEmpty
- Create_ShouldThrowException_WhenFullNameNull
- Create_ShouldThrowException_WhenEmailInvalid

// Business Logic Tests
- UpdatePassword_ShouldSucceed_WhenValidPassword
- UpdatePassword_ShouldThrowException_WhenPasswordEmpty
- UpdatePassword_ShouldHashPassword_WhenUpdated
- UpdateProfile_ShouldSucceed_WhenValidData
- UpdateProfile_ShouldThrowException_WhenFullNameEmpty
- UpdateProfile_ShouldThrowException_WhenEmailInvalid

// State Tests
- CreatedAt_ShouldBeSet_WhenUserCreated
- UpdatedAt_ShouldBeSet_WhenUserCreated
- UpdatedAt_ShouldChange_WhenProfileUpdated
- UpdatedAt_ShouldChange_WhenPasswordUpdated
```

**Example Test:**

```csharp
using FluentAssertions;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Tests.Entities;

public class UserTests : TestBase
{
    [Fact]
    public void Create_ShouldSucceed_WhenValidData()
    {
        // Arrange
        var username = "testuser";
        var password = "password123";
        var fullName = "Test User";
        var email = Email.Create("test@example.com");

        // Act
        var user = User.Create(username, password, fullName, email);

        // Assert
        user.Should().NotBeNull();
        user.Username.Should().Be(username);
        user.FullName.Should().Be(fullName);
        user.Email.Should().Be(email);
        user.PasswordHash.Should().NotBe(password); // Should be hashed
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldThrowException_WhenUsernameEmpty()
    {
        // Arrange
        var email = Email.Create("test@example.com");

        // Act
        var act = () => User.Create("", "password123", "Test User", email);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*Username*required*");
    }

    [Fact]
    public void UpdatePassword_ShouldSucceed_WhenValidPassword()
    {
        // Arrange
        var user = User.Create("testuser", "oldpassword", "Test User",
            Email.Create("test@example.com"));
        var oldPasswordHash = user.PasswordHash;
        var oldUpdatedAt = user.UpdatedAt;

        System.Threading.Thread.Sleep(10); // Ensure time difference

        // Act
        user.UpdatePassword("newpassword123");

        // Assert
        user.PasswordHash.Should().NotBe(oldPasswordHash);
        user.PasswordHash.Should().NotBe("newpassword123"); // Should be hashed
        user.UpdatedAt.Should().BeAfter(oldUpdatedAt);
    }
}
```

---

### 2. Project Entity Tests

**File:** `TaskManagement.Domain.Tests/Entities/ProjectTests.cs`

**Test Coverage:**

```csharp
// Factory Method Tests
- Create_ShouldSucceed_WhenValidData
- Create_ShouldThrowException_WhenNameEmpty
- Create_ShouldThrowException_WhenDescriptionEmpty
- Create_ShouldThrowException_WhenOwnerIdInvalid

// Business Logic Tests
- Update_ShouldSucceed_WhenValidData
- Update_ShouldThrowException_WhenNameEmpty
- Update_ShouldUpdateTimestamp_WhenUpdated
- AddTask_ShouldSucceed_WhenValidTask
- RemoveTask_ShouldSucceed_WhenTaskExists
- Tasks_ShouldBeInitializedEmpty_WhenProjectCreated

// Relationship Tests
- Tasks_ShouldContainAddedTask
- Tasks_ShouldNotContainRemovedTask
```

**Example Test:**

```csharp
[Fact]
public void AddTask_ShouldSucceed_WhenValidTask()
{
    // Arrange
    var project = Project.Create("Test Project", "Description", 1);
    var task = TaskManagement.Domain.Entities.Task.Create(
        "Test Task",
        "Description",
        project.Id,
        1,
        TaskStatus.ToDo,
        Priority.Medium
    );

    // Act
    project.AddTask(task);

    // Assert
    project.Tasks.Should().Contain(task);
    project.Tasks.Should().HaveCount(1);
}
```

---

### 3. Task Entity Tests

**File:** `TaskManagement.Domain.Tests/Entities/TaskTests.cs`

**Test Coverage:**

```csharp
// Factory Method Tests
- Create_ShouldSucceed_WhenValidData
- Create_ShouldThrowException_WhenTitleEmpty
- Create_ShouldThrowException_WhenDescriptionEmpty
- Create_ShouldThrowException_WhenProjectIdInvalid
- Create_ShouldThrowException_WhenAssignedToInvalid

// Status Transition Tests
- UpdateStatus_ShouldSucceed_WhenValidStatus
- UpdateStatus_ShouldUpdateTimestamp
- MarkAsCompleted_ShouldSetCompletedDate
- MarkAsInProgress_ShouldClearCompletedDate

// Assignment Tests
- AssignTo_ShouldSucceed_WhenValidUserId
- AssignTo_ShouldUpdateTimestamp
- Unassign_ShouldClearAssignedTo

// Priority Tests
- UpdatePriority_ShouldSucceed_WhenValidPriority
- UpdatePriority_ShouldUpdateTimestamp

// Comment Tests
- AddComment_ShouldSucceed_WhenValidComment
- Comments_ShouldBeInitializedEmpty_WhenTaskCreated
```

**Example Test:**

```csharp
[Fact]
public void UpdateStatus_ShouldSucceed_WhenValidStatus()
{
    // Arrange
    var task = TaskManagement.Domain.Entities.Task.Create(
        "Test Task",
        "Description",
        1,
        1,
        TaskStatus.ToDo,
        Priority.Medium
    );
    var oldUpdatedAt = task.UpdatedAt;

    System.Threading.Thread.Sleep(10);

    // Act
    task.UpdateStatus(TaskStatus.InProgress);

    // Assert
    task.Status.Should().Be(TaskStatus.InProgress);
    task.UpdatedAt.Should().BeAfter(oldUpdatedAt);
}

[Fact]
public void MarkAsCompleted_ShouldSetCompletedDate()
{
    // Arrange
    var task = TaskManagement.Domain.Entities.Task.Create(
        "Test Task",
        "Description",
        1,
        1,
        TaskStatus.ToDo,
        Priority.Medium
    );

    // Act
    task.UpdateStatus(TaskStatus.Done);

    // Assert
    task.Status.Should().Be(TaskStatus.Done);
    task.CompletedDate.Should().NotBeNull();
    task.CompletedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
}
```

---

### 4. Comment Entity Tests

**File:** `TaskManagement.Domain.Tests/Entities/CommentTests.cs`

**Test Coverage:**

```csharp
// Factory Method Tests
- Create_ShouldSucceed_WhenValidData
- Create_ShouldThrowException_WhenContentEmpty
- Create_ShouldThrowException_WhenTaskIdInvalid
- Create_ShouldThrowException_WhenUserIdInvalid

// Business Logic Tests
- Update_ShouldSucceed_WhenValidContent
- Update_ShouldThrowException_WhenContentEmpty
- Update_ShouldUpdateTimestamp_WhenUpdated

// State Tests
- CreatedAt_ShouldBeSet_WhenCommentCreated
- UpdatedAt_ShouldBeSet_WhenCommentCreated
- UpdatedAt_ShouldChange_WhenCommentUpdated
```

---

### 5. ActivityLog Entity Tests

**File:** `TaskManagement.Domain.Tests/Entities/ActivityLogTests.cs`

**Test Coverage:**

```csharp
// Factory Method Tests
- Create_ShouldSucceed_WhenValidData
- Create_ShouldThrowException_WhenActionEmpty
- Create_ShouldThrowException_WhenEntityTypeEmpty
- Create_ShouldThrowException_WhenUserIdInvalid

// State Tests
- Timestamp_ShouldBeSet_WhenActivityCreated
- Timestamp_ShouldBeUtc
- OldValue_ShouldBeNullable
- NewValue_ShouldBeNullable
```

---

### 6. Email Value Object Tests (Extended)

**File:** `TaskManagement.Domain.Tests/ValueObjects/EmailTests.cs`

**Extend existing tests with:**

```csharp
// Additional Edge Cases
- Email_ShouldThrowException_WhenContainsSpaces
- Email_ShouldThrowException_WhenMultipleAtSymbols
- Email_ShouldThrowException_WhenStartsWithDot
- Email_ShouldThrowException_WhenEndsWithDot
- Email_ShouldThrowException_WhenConsecutiveDots
- Email_ShouldThrowException_WhenInvalidTLD
- Email_ShouldThrowException_WhenTooLong

// Equality Tests
- Email_ShouldBeEqual_WhenSameValue
- Email_ShouldNotBeEqual_WhenDifferentValue
- Email_GetHashCode_ShouldBeSame_WhenSameValue

// ToString Tests
- ToString_ShouldReturnEmailValue
```

---

### 7. TaskStatus Enum Tests

**File:** `TaskManagement.Domain.Tests/Enums/TaskStatusTests.cs`

**Test Coverage:**

```csharp
// Enum Value Tests
- TaskStatus_ShouldHaveToDoValue
- TaskStatus_ShouldHaveInProgressValue
- TaskStatus_ShouldHaveDoneValue

// String Conversion Tests
- ToString_ShouldReturnCorrectValue_ForEachStatus
- Parse_ShouldReturnCorrectEnum_WhenValidString
```

---

### 8. Priority Enum Tests

**File:** `TaskManagement.Domain.Tests/Enums/PriorityTests.cs`

**Test Coverage:**

```csharp
// Enum Value Tests
- Priority_ShouldHaveLowValue
- Priority_ShouldHaveMediumValue
- Priority_ShouldHaveHighValue

// String Conversion Tests
- ToString_ShouldReturnCorrectValue_ForEachPriority
- Parse_ShouldReturnCorrectEnum_WhenValidString
```

---

## Testing Patterns & Best Practices

### AAA Pattern

Always follow Arrange-Act-Assert pattern:

```csharp
[Fact]
public void SomeMethod_ShouldDoSomething_WhenCondition()
{
    // Arrange - Set up test data and dependencies
    var input = "test";

    // Act - Execute the method under test
    var result = MethodUnderTest(input);

    // Assert - Verify the outcome
    result.Should().Be(expected);
}
```

### Test Naming Convention

Use the pattern: `MethodName_ShouldExpectedBehavior_WhenCondition`

Examples:

- `Create_ShouldSucceed_WhenValidData`
- `UpdatePassword_ShouldThrowException_WhenPasswordEmpty`
- `AddTask_ShouldUpdateCollection_WhenValidTask`

### FluentAssertions

Use FluentAssertions for readable assertions:

```csharp
// Good
result.Should().NotBeNull();
result.Should().Be(expected);
result.Should().BeGreaterThan(0);
result.Should().Contain(item);

// Avoid
Assert.NotNull(result);
Assert.Equal(expected, result);
```

### Exception Testing

Test exceptions with descriptive messages:

```csharp
var act = () => User.Create("", "password", "name", email);

act.Should().Throw<DomainException>()
    .WithMessage("*Username*required*");
```

### Time-Related Assertions

Use `BeCloseTo` for time comparisons:

```csharp
user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
```

---

## Acceptance Criteria

### Functional Requirements

- ✅ All entity factory methods tested (happy path + validation)
- ✅ All business logic methods tested
- ✅ All value objects tested thoroughly
- ✅ All enums tested
- ✅ Exception scenarios covered
- ✅ Edge cases and boundary conditions tested
- ✅ State changes and timestamp updates verified

### Technical Requirements

- ✅ All tests pass (`dotnet test`)
- ✅ No build warnings
- ✅ Tests follow AAA pattern
- ✅ Tests use FluentAssertions
- ✅ Test names follow convention
- ✅ At least 90% domain layer code coverage
- ✅ Each test file has proper namespace and using statements

### Code Quality Requirements

- ✅ Each test is independent and isolated
- ✅ No test interdependencies
- ✅ Clear and descriptive test names
- ✅ One logical assertion per test (mostly)
- ✅ Tests are fast (no external dependencies)

---

## File Structure

```
TaskManagement.Domain.Tests/
├── Entities/
│   ├── UserTests.cs           (15-20 tests)
│   ├── ProjectTests.cs        (10-15 tests)
│   ├── TaskTests.cs           (15-20 tests)
│   ├── CommentTests.cs        (8-10 tests)
│   └── ActivityLogTests.cs    (6-8 tests)
├── ValueObjects/
│   └── EmailTests.cs          (15+ tests, extend existing)
├── Enums/
│   ├── TaskStatusTests.cs     (5 tests)
│   └── PriorityTests.cs       (5 tests)
└── TestBase.cs                (existing)
```

**Expected Total:** 80-100 tests

---

## Implementation Steps

### Step 1: Create Entity Test Files (30 min)

1. Create `Entities/` folder in Domain.Tests
2. Create UserTests.cs with factory and business logic tests
3. Create ProjectTests.cs with CRUD and relationship tests
4. Create TaskTests.cs with status, priority, assignment tests
5. Create CommentTests.cs with factory and update tests
6. Create ActivityLogTests.cs with factory and state tests

### Step 2: Extend Value Object Tests (15 min)

1. Extend EmailTests.cs with additional edge cases
2. Add equality and ToString tests

### Step 3: Create Enum Tests (15 min)

1. Create `Enums/` folder in Domain.Tests
2. Create TaskStatusTests.cs
3. Create PriorityTests.cs

### Step 4: Run Tests & Fix Issues (30 min)

1. Run `dotnet test` from solution directory
2. Fix any failing tests
3. Ensure all tests are green
4. Verify code coverage

### Step 5: Review & Refactor (30 min)

1. Review test quality and coverage
2. Refactor any duplicate test setup code
3. Add any missing edge cases
4. Ensure consistent naming and structure

---

## Common Pitfalls to Avoid

### ❌ Don't: Test Private Methods

Only test public API. Private methods are implementation details.

### ❌ Don't: Have Test Interdependencies

Each test should be completely independent.

```csharp
// Bad - tests depend on execution order
public class BadTests
{
    private User _user;

    [Fact]
    public void Test1_CreateUser()
    {
        _user = User.Create(...);
    }

    [Fact]
    public void Test2_UpdateUser()
    {
        _user.UpdatePassword(...); // Depends on Test1!
    }
}

// Good - each test is independent
public class GoodTests
{
    [Fact]
    public void CreateUser_ShouldSucceed()
    {
        var user = User.Create(...);
        user.Should().NotBeNull();
    }

    [Fact]
    public void UpdatePassword_ShouldSucceed()
    {
        var user = User.Create(...);
        user.UpdatePassword(...);
        // Assertions...
    }
}
```

### ❌ Don't: Use Magic Values

Use descriptive constants or variables.

```csharp
// Bad
var user = User.Create("abc", "123", "xyz", email);

// Good
var username = "testuser";
var password = "password123";
var fullName = "Test User";
var user = User.Create(username, password, fullName, email);
```

### ❌ Don't: Test Multiple Concerns in One Test

Keep tests focused on one behavior.

```csharp
// Bad - testing multiple things
[Fact]
public void User_ShouldWorkCorrectly()
{
    var user = User.Create(...);
    user.Should().NotBeNull();
    user.UpdatePassword(...);
    user.PasswordHash.Should().NotBeEmpty();
    user.UpdateProfile(...);
    user.FullName.Should().Be(...);
}

// Good - separate tests
[Fact]
public void Create_ShouldSucceed_WhenValidData() { ... }

[Fact]
public void UpdatePassword_ShouldChangeHash() { ... }

[Fact]
public void UpdateProfile_ShouldChangeFullName() { ... }
```

---

## Deliverables Checklist

- [ ] `Entities/UserTests.cs` (15-20 tests)
- [ ] `Entities/ProjectTests.cs` (10-15 tests)
- [ ] `Entities/TaskTests.cs` (15-20 tests)
- [ ] `Entities/CommentTests.cs` (8-10 tests)
- [ ] `Entities/ActivityLogTests.cs` (6-8 tests)
- [ ] `ValueObjects/EmailTests.cs` (extended to 15+ tests)
- [ ] `Enums/TaskStatusTests.cs` (5 tests)
- [ ] `Enums/PriorityTests.cs` (5 tests)
- [ ] All tests passing (`dotnet test`)
- [ ] 90%+ domain layer coverage
- [ ] No build warnings
- [ ] Code follows testing best practices

---

## Success Metrics

- **Test Count:** 80-100 tests
- **Pass Rate:** 100% (all tests passing)
- **Coverage:** 90%+ domain layer
- **Build:** Clean (0 errors, 0 warnings)
- **Quality:** AAA pattern, FluentAssertions, clear naming

---

## Notes

- Focus on **business logic** and **validation** tests
- Don't test framework behavior (e.g., EF Core)
- Keep tests **fast** (no database, no I/O)
- Tests should be **deterministic** (same result every time)
- Use `BeCloseTo` for time comparisons (DateTime can vary slightly)
- Fully qualify `System.Threading.Tasks.Task` to avoid collision with domain Task entity

---

## Review Criteria

When submitting for review, ensure:

1. All tests pass
2. Code coverage report shows 90%+ domain coverage
3. All deliverables complete
4. Tests follow best practices
5. No build warnings
6. Test names are descriptive and consistent
