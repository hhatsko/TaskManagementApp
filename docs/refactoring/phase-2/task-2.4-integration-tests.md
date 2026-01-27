# Task 2.4: Integration Tests

**Phase:** 2 - Testing Infrastructure  
**Priority:** P2 (Medium)  
**Dependencies:** Task 2.3 (Service Layer Tests Complete)  
**Estimated Effort:** 4 hours

---

## Objective

Write comprehensive integration tests for GraphQL API and data persistence to ensure end-to-end functionality, achieve 70%+ API/Infrastructure coverage, and validate the complete application stack.

---

## Scope

### In Scope

- **GraphQL Mutation Tests:**
  - User registration and login
  - Project CRUD operations
  - Task CRUD operations
  - Comment operations
  - Authorization in GraphQL layer

- **GraphQL Query Tests:**
  - Fetch projects
  - Fetch tasks
  - Fetch user data
  - Authorization checks

- **Database Integration:**
  - Entity persistence with SQL Server LocalDB
  - Relationship integrity (FK constraints)
  - Transaction handling
  - Isolated database per test run

- **API Layer:**
  - Request/response flow
  - GraphQL Input mapping to DTOs
  - Authorization headers
  - Error responses (from service validation)

### Out of Scope

- Domain tests (Task 2.2 - complete)
- Service tests (Task 2.3 - complete)
- Frontend tests
- Load/performance testing
- External API integration

---

## Current Coverage Status

From actual measurements:

- **API Layer**: 7.6% coverage
- **Infrastructure Layer**: 0% coverage
- **Target**: 70%+ for both layers

---

## Implementation Requirements

### 1. User Authentication Tests

**File:** `TaskManagement.Integration.Tests/GraphQL/UserMutationTests.cs`

**Test Coverage:**

```csharp
// Registration Tests
- Register_ShouldCreateUser_WhenValidData
- Register_ShouldReturnToken_WhenSuccessful
- Register_ShouldPersistUser_ToDatabase
- Register_ShouldHashPassword_BeforeStoring
- Register_ShouldReturnError_WhenEmailExists
- Register_ShouldReturnError_WhenValidationFails (validation in service layer)

// Login Tests
- Login_ShouldReturnToken_WhenCredentialsValid
- Login_ShouldReturnError_WhenCredentialsInvalid
- Login_ShouldReturnError_WhenUserNotFound
- Login_ShouldVerifyPassword_FromDatabase
```

**Example Test:**

```csharp
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

public class UserMutationTests : TestBase
{
    public UserMutationTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task Register_ShouldCreateUser_WhenValidData()
    {
        // Arrange
        var mutation = @"
            mutation {
                register(input: {
                    email: ""newuser@test.com""
                    password: ""Password123!""
                    firstName: ""John""
                    lastName: ""Doe""
                }) {
                    user {
                        email
                        firstName
                        lastName
                    }
                    token
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.Should().NotBeNull();
        response["data"]!["register"]!["user"]!["email"]!.ToString()
            .Should().Be("newuser@test.com");
        response["data"]!["register"]!["token"]!.ToString()
            .Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_ShouldPersistUser_ToDatabase()
    {
        // Arrange
        var mutation = @"
            mutation {
                register(input: {
                    email: ""persist@test.com""
                    password: ""Password123!""
                    firstName: ""Test""
                    lastName: ""User""
                }) {
                    user {
                        id
                    }
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);
        var userId = response["data"]!["register"]!["user"]!["id"]!.ToString();

        // Assert - Query database directly
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var user = await context.Users.FindAsync(int.Parse(userId));

        user.Should().NotBeNull();
        user!.Email.Value.Should().Be("persist@test.com");
    }
}
```

---

### 2. Project Integration Tests

**File:** `TaskManagement.Integration.Tests/GraphQL/ProjectMutationTests.cs`

**Test Coverage:**

```csharp
// Create Tests
- CreateProject_ShouldPersist_WhenAuthenticated
- CreateProject_ShouldSetOwner_ToCurrentUser
- CreateProject_ShouldReturnError_WhenNotAuthenticated
- CreateProject_ShouldReturnError_WhenValidationFails
- CreateProject_ShouldInitializeMembers_WithOwner

// Update Tests
- UpdateProject_ShouldPersist_WhenOwner
- UpdateProject_ShouldReturnError_WhenNotOwner
- UpdateProject_ShouldReturnError_WhenNotAuthenticated
- UpdateProject_ShouldReturnError_WhenProjectNotFound

// Delete Tests
- DeleteProject_ShouldRemove_WhenOwner
- DeleteProject_ShouldReturnError_WhenNotOwner
- DeleteProject_ShouldCascadeDelete_Tasks

// Member Management Tests
- AddMember_ShouldPersist_WhenOwner
- RemoveMember_ShouldPersist_WhenOwner
- AddMember_ShouldReturnError_WhenNotOwner

// Query Tests
- GetProjects_ShouldReturnUserProjects_WhenAuthenticated
- GetProject_ShouldReturnDetails_WhenMember
- GetProject_ShouldReturnError_WhenNotMember
```

**Example Test:**

```csharp
[Fact]
public async Task CreateProject_ShouldPersist_WhenAuthenticated()
{
    // Arrange
    var token = await GetAuthTokenAsync("owner@test.com", "Password123!");
    var mutation = @"
        mutation {
            createProject(input: {
                name: ""Test Project""
                description: ""Test Description""
            }) {
                id
                name
                description
                ownerId
            }
        }";

    // Act
    var response = await ExecuteGraphQLAsync(mutation, token);

    // Assert
    response["data"]!["createProject"]!["name"]!.ToString()
        .Should().Be("Test Project");

    var projectId = int.Parse(response["data"]!["createProject"]!["id"]!.ToString());

    // Verify database persistence
    using var scope = Factory.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
    var project = await context.Projects.FindAsync(projectId);

    project.Should().NotBeNull();
    project!.Name.Should().Be("Test Project");
}

[Fact]
public async Task UpdateProject_ShouldReturnError_WhenNotOwner()
{
    // Arrange
    var ownerToken = await GetAuthTokenAsync("owner@test.com", "Password123!");
    var memberToken = await GetAuthTokenAsync("member@test.com", "Password123!");

    var projectId = await CreateProjectAsync("Project", "Desc", ownerToken);

    var mutation = $@"
        mutation {{
            updateProject(id: {projectId}, input: {{
                name: ""Updated Name""
                description: ""Updated Description""
            }}) {{
                id
            }}
        }}";

    // Act
    var response = await ExecuteGraphQLAsync(mutation, memberToken);

    // Assert
    response["errors"].Should().NotBeNull();
    response["errors"]![0]!["message"]!.ToString()
        .Should().Contain("Unauthorized");
}
```

---

### 3. Task Integration Tests

**File:** `TaskManagement.Integration.Tests/GraphQL/TaskMutationTests.cs`

**Test Coverage:**

```csharp
// Create Tests
- CreateTask_ShouldPersist_WhenAuthorized
- CreateTask_ShouldReturnError_WhenProjectNotFound
- CreateTask_ShouldReturnError_WhenNotAuthorized
- CreateTask_ShouldSetDefaultStatus_ToDo

// Update Tests
- UpdateTask_ShouldPersist_WhenAuthorized
- UpdateTask_ShouldReturnError_WhenNotAuthorized
- UpdateTask_ShouldReturnError_WhenTaskNotFound

// Status Update Tests
- UpdateTaskStatus_ShouldPersist_WhenValidTransition
- UpdateTaskStatus_ShouldSetCompletedDate_WhenDone
- UpdateTaskStatus_ShouldReturnError_WhenInvalidTransition
- UpdateTaskStatus_ShouldClearCompletedDate_WhenReopened

// Assignment Tests
- AssignTask_ShouldPersist_WhenAuthorized
- UnassignTask_ShouldPersist_WhenAuthorized
- AssignTask_ShouldReturnError_WhenUserNotFound

// Query Tests
- GetTask_ShouldReturnDetails_WhenAuthorized
- GetProjectTasks_ShouldReturnAll_WhenMember
- GetProjectTasks_ShouldReturnError_WhenNotMember

// Comment Tests
- AddComment_ShouldPersist_WhenAuthorized
- AddComment_ShouldLinkToTask_Correctly
- DeleteComment_ShouldRemove_WhenOwner
- DeleteComment_ShouldReturnError_WhenNotOwner
```

**Example Test:**

```csharp
[Fact]
public async Task UpdateTaskStatus_ShouldSetCompletedDate_WhenDone()
{
    // Arrange
    var token = await GetAuthTokenAsync("user@test.com", "Password123!");
    var projectId = await CreateProjectAsync("Project", "Desc", token);
    var taskId = await CreateTaskAsync(projectId, "Task", "Desc", token);

    var mutation = $@"
        mutation {{
            updateTaskStatus(id: {taskId}, input: {{
                status: DONE
            }}) {{
                id
                status
                completedDate
            }}
        }}";

    // Act
    var response = await ExecuteGraphQLAsync(mutation, token);

    // Assert
    response["data"]!["updateTaskStatus"]!["status"]!.ToString()
        .Should().Be("DONE");
    response["data"]!["updateTaskStatus"]!["completedDate"]!.ToString()
        .Should().NotBeNullOrEmpty();

    // Verify database persistence
    using var scope = Factory.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
    var task = await context.Tasks.FindAsync(taskId);

    task.Should().NotBeNull();
    task!.CompletedDate.Should().NotBeNull();
}
```

---

### 4. Query Integration Tests

**File:** `TaskManagement.Integration.Tests/GraphQL/QueryTests.cs`

**Test Coverage:**

```csharp
// Project Queries
- GetProjects_ShouldReturnUserProjects_WhenAuthenticated
- GetProjects_ShouldReturnEmpty_WhenNoProjects
- GetProject_ShouldReturnDetails_WhenMember
- GetProject_ShouldReturnError_WhenNotMember
- GetProject_ShouldIncludeTasks_WhenRequested

// Task Queries
- GetTask_ShouldReturnDetails_WhenAuthorized
- GetTask_ShouldReturnError_WhenNotAuthorized
- GetProjectTasks_ShouldReturnAll_WhenMember
- GetProjectTasks_ShouldFilterByStatus_WhenRequested
- GetProjectTasks_ShouldFilterByAssignee_WhenRequested

// User Queries
- GetCurrentUser_ShouldReturnProfile_WhenAuthenticated
- GetCurrentUser_ShouldReturnError_WhenNotAuthenticated
```

---

## TestBase Enhancements

**Update:** `TaskManagement.Integration.Tests/TestBase.cs`

**Add Helper Methods:**

```csharp
public abstract class TestBase : IClassFixture<WebApplicationFactory<Program>>
{
    protected readonly WebApplicationFactory<Program> Factory;
    protected readonly HttpClient Client;
    private readonly string _databaseName;

    protected TestBase(WebApplicationFactory<Program> factory)
    {
        _databaseName = $"TaskManagementTest_{Guid.NewGuid()}";

        Factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskManagementDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add SQL Server LocalDB with unique database per test
                services.AddDbContext<TaskManagementDbContext>(options =>
                {
                    options.UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database={_databaseName};Trusted_Connection=true;MultipleActiveResultSets=true");
                });

                // Build and create database
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
                context.Database.EnsureCreated();
            });
        });

        Client = Factory.CreateClient();
    }

    // Cleanup database after test
    public void Dispose()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        context.Database.EnsureDeleted();
    }

    protected async Task<JsonElement> ExecuteGraphQLAsync(string query, string? token = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/graphql")
        {
            Content = JsonContent.Create(new { query })
        };

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Add("Authorization", $"Bearer {token}");
        }

        var response = await Client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(content).RootElement;
    }

    protected async Task<string> GetAuthTokenAsync(string email, string password)
    {
        // Register user if not exists
        var registerMutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""{password}""
                    firstName: ""Test""
                    lastName: ""User""
                }}) {{
                    token
                }}
            }}";

        var response = await ExecuteGraphQLAsync(registerMutation);

        if (response.TryGetProperty("data", out var data) &&
            data.TryGetProperty("register", out var register))
        {
            return register.GetProperty("token").GetString()!;
        }

        // Login if already exists
        var loginMutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""{password}""
                }}) {{
                    token
                }}
            }}";

        response = await ExecuteGraphQLAsync(loginMutation);
        return response["data"]!["login"]!["token"]!.GetString()!;
    }

    protected async Task<int> CreateProjectAsync(string name, string description, string token)
    {
        var mutation = $@"
            mutation {{
                createProject(input: {{
                    name: ""{name}""
                    description: ""{description}""
                }}) {{
                    id
                }}
            }}";

        var response = await ExecuteGraphQLAsync(mutation, token);
        return int.Parse(response["data"]!["createProject"]!["id"]!.ToString());
    }

    protected async Task<int> CreateTaskAsync(int projectId, string title, string description, string token)
    {
        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""{title}""
                    description: ""{description}""
                    priority: MEDIUM
                }}) {{
                    id
                }}
            }}";

        var response = await ExecuteGraphQLAsync(mutation, token);
        return int.Parse(response["data"]!["createTask"]!["id"]!.ToString());
    }
}
```

---

## Testing Patterns & Best Practices

### Database Verification Pattern

```csharp
// After mutation, verify database state
using var scope = Factory.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
var entity = await context.SomeEntities.FindAsync(id);

entity.Should().NotBeNull();
entity!.Property.Should().Be(expectedValue);
```

### Authorization Testing Pattern

```csharp
// Test 1: Authorized user can perform action
[Fact]
public async Task Action_ShouldSucceed_WhenAuthorized()
{
    var token = await GetAuthTokenAsync("owner@test.com", "Password123!");
    var response = await ExecuteGraphQLAsync(mutation, token);
    response["errors"].Should().BeNull();
}

// Test 2: Unauthorized user cannot perform action
[Fact]
public async Task Action_ShouldReturnError_WhenNotAuthorized()
{
    var token = await GetAuthTokenAsync("other@test.com", "Password123!");
    var response = await ExecuteGraphQLAsync(mutation, token);
    response["errors"].Should().NotBeNull();
}

// Test 3: Unauthenticated request fails
[Fact]
public async Task Action_ShouldReturnError_WhenNotAuthenticated()
{
    var response = await ExecuteGraphQLAsync(mutation); // No token
    response["errors"].Should().NotBeNull();
}
```

### GraphQL Error Checking

```csharp
// Check for successful response
response["errors"].Should().BeNull();
response["data"]!["mutationName"].Should().NotBeNull();

// Check for error response
response["errors"].Should().NotBeNull();
response["errors"]![0]!["message"]!.ToString()
    .Should().Contain("Expected error message");
```

---

## Acceptance Criteria

### Functional Requirements

- ✅ User authentication flow tested (register, login)
- ✅ Project CRUD operations tested
- ✅ Task CRUD operations tested
- ✅ Comment operations tested
- ✅ All GraphQL mutations tested
- ✅ All GraphQL queries tested
- ✅ Authorization scenarios tested
- ✅ Database persistence verified
- ✅ Error responses validated

### Technical Requirements

- ✅ All tests pass (`dotnet test`)
- ✅ No build warnings
- ✅ Tests use WebApplicationFactory
- ✅ InMemory database for isolation
- ✅ Tests are independent (no shared state)
- ✅ At least 70% API layer coverage
- ✅ At least 70% Infrastructure layer coverage
- ✅ Helper methods in TestBase

### Code Quality Requirements

- ✅ Each test is independent
- ✅ Clear test names
- ✅ AAA pattern followed
- ✅ FluentAssertions used
- ✅ Proper async/await
- ✅ Database state verified

---

## File Structure

```
TaskManagement.Integration.Tests/
├── GraphQL/
│   ├── MutationTests.cs          (existing, 2 tests)
│   ├── UserMutationTests.cs      (10-12 tests, new)
│   ├── ProjectMutationTests.cs   (15-18 tests, new)
│   ├── TaskMutationTests.cs      (18-22 tests, new)
│   └── QueryTests.cs             (10-12 tests, new)
└── TestBase.cs                   (enhance with helpers)
```

**Expected Total**: 55-66 new tests (+ 2 existing = 57-68 total integration tests)

---

## Implementation Steps

### Step 1: Enhance TestBase (30 min)

1. Add ExecuteGraphQLAsync helper
2. Add GetAuthTokenAsync helper
3. Add CreateProjectAsync helper
4. Add CreateTaskAsync helper
5. Configure InMemory database per test

### Step 2: Create UserMutationTests (45 min)

1. Registration tests (create, persist, hash password)
2. Login tests (token, credentials validation)
3. Error scenarios (duplicate email, invalid credentials)

### Step 3: Create ProjectMutationTests (1h)

1. CRUD tests (create, update, delete)
2. Authorization tests (owner, admin, member)
3. Member management tests
4. Database persistence verification

### Step 4: Create TaskMutationTests (1.5h)

1. CRUD tests
2. Status transition tests
3. Assignment tests
4. Comment tests
5. Authorization tests
6. Database persistence verification

### Step 5: Create QueryTests (45 min)

1. Project queries
2. Task queries
3. User queries
4. Authorization checks

### Step 6: Run Tests & Verify Coverage (30 min)

1. Run `dotnet test`
2. Fix any failing tests
3. Run coverage analysis
4. Verify 70%+ API/Infrastructure coverage

---

## Common Pitfalls to Avoid

### ❌ Don't: Share State Between Tests

```csharp
// Bad - tests depend on execution order
private int _sharedProjectId;

[Fact]
public async Task Test1_CreateProject()
{
    _sharedProjectId = await CreateProjectAsync(...);
}

[Fact]
public async Task Test2_UpdateProject()
{
    await UpdateProjectAsync(_sharedProjectId, ...);
}

// Good - each test creates its own data
[Fact]
public async Task UpdateProject_ShouldSucceed()
{
    var projectId = await CreateProjectAsync(...);
    await UpdateProjectAsync(projectId, ...);
}
```

### ❌ Don't: Forget to Verify Database Persistence

```csharp
// Bad - only checking GraphQL response
var response = await ExecuteGraphQLAsync(mutation);
response["data"]!["createProject"].Should().NotBeNull();

// Good - also verify database
var response = await ExecuteGraphQLAsync(mutation);
var projectId = response["data"]!["createProject"]!["id"]!;

using var scope = Factory.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
var project = await context.Projects.FindAsync(projectId);
project.Should().NotBeNull();
```

### ❌ Don't: Reuse Database Across Tests

```csharp
// Bad - shared database between tests
services.AddDbContext<TaskManagementDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SharedTestDb"));

// Good - unique database per test with cleanup
private readonly string _databaseName = $"TaskManagementTest_{Guid.NewGuid()}";
services.AddDbContext<TaskManagementDbContext>(options =>
    options.UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database={_databaseName}"));

// Cleanup in Dispose
context.Database.EnsureDeleted();
```

---

## Deliverables Checklist

- [ ] `GraphQL/UserMutationTests.cs` (10-12 tests)
- [ ] `GraphQL/ProjectMutationTests.cs` (15-18 tests)
- [ ] `GraphQL/TaskMutationTests.cs` (18-22 tests)
- [ ] `GraphQL/QueryTests.cs` (10-12 tests)
- [ ] `TestBase.cs` enhanced with helpers
- [ ] All tests passing (`dotnet test`)
- [ ] 70%+ API layer coverage
- [ ] 70%+ Infrastructure layer coverage
- [ ] No build warnings
- [ ] Code follows testing best practices

---

## Success Metrics

- **Test Count**: 55-66 new tests (57-68 total integration tests)
- **Pass Rate**: 100% (all tests passing)
- **API Coverage**: 70%+ (from 7.6%)
- **Infrastructure Coverage**: 70%+ (from 0%)
- **Overall Coverage**: 60%+ (from 28.4%)
- **Build**: Clean (0 errors, 0 warnings)
- **Quality**: AAA pattern, FluentAssertions, database verification

---SQL Server LocalDB\*\* for production-parity tests

- Each test uses **unique database** (created/deleted per test run)
- **Verify database persistence** after mutations
- Test **authorization** at API layer
- Test **error scenarios** (not found, unauthorized, validation)
- Use **helper methods** to reduce test boilerplate
- **Cleanup databases** in Dispose to avoid clutter
- Tests enforce real **FK constraints** and **unique indexes**
- LocalDB is **fast enough** for CI/CD pipelinesions
- Test **authorization** at API layer
- Test **error scenarios** (not found, unauthorized, validation)
- Use **helper methods** to reduce test boilerplate
- Keep tests **fast** (should run in seconds)

---

## Review Criteria

When submitting for review, ensure:

1. All tests pass
2. Code coverage report shows 70%+ API/Infrastructure coverage
3. All deliverables complete
4. Tests follow best practices
5. No build warnings
6. Each test is independent
7. Database persistence verified
8. Authorization scenarios tested
