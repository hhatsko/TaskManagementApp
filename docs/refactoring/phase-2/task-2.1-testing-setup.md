# Task 2.1: Testing Infrastructure Setup

**Priority:** P0  
**Estimated Time:** 2-3 hours  
**Dependencies:** Phase 1 Complete ✅  
**Phase:** 2 - Testing Infrastructure

---

## Context

Phase 1 achieved 9.5/10 architecture with Clean Architecture, but has **zero test coverage**. This is critical for mid/senior level work.

**Current State**: 0% test coverage  
**Target**: Testing infrastructure ready for unit and integration tests

---

## Objectives

1. Set up xUnit test projects
2. Configure test dependencies (Moq, FluentAssertions)
3. Create test base classes and helpers
4. Write first smoke tests to verify setup
5. Configure test running in VS Code

---

## Implementation Steps

### Step 1: Create Test Projects

Create 3 test projects following Clean Architecture layers:

```powershell
cd C:\ze_courses\TaskManagementApp\backend

# Domain tests
dotnet new xunit -n TaskManagement.Domain.Tests
dotnet sln add TaskManagement.Domain.Tests/TaskManagement.Domain.Tests.csproj
dotnet add TaskManagement.Domain.Tests reference TaskManagement.Domain/TaskManagement.Domain.csproj

# Application tests
dotnet new xunit -n TaskManagement.Application.Tests
dotnet sln add TaskManagement.Application.Tests/TaskManagement.Application.Tests.csproj
dotnet add TaskManagement.Application.Tests reference TaskManagement.Application/TaskManagement.Application.csproj
dotnet add TaskManagement.Application.Tests reference TaskManagement.Domain/TaskManagement.Domain.csproj

# Integration tests
dotnet new xunit -n TaskManagement.Integration.Tests
dotnet sln add TaskManagement.Integration.Tests/TaskManagement.Integration.Tests.csproj
dotnet add TaskManagement.Integration.Tests reference TaskManagement.API/TaskManagement.API.csproj
```

---

### Step 2: Add Testing NuGet Packages

```powershell
# Domain.Tests
cd TaskManagement.Domain.Tests
dotnet add package Moq --version 4.20.72
dotnet add package FluentAssertions --version 6.12.2

# Application.Tests
cd ../TaskManagement.Application.Tests
dotnet add package Moq --version 4.20.72
dotnet add package FluentAssertions --version 6.12.2
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 10.0.2

# Integration.Tests
cd ../TaskManagement.Integration.Tests
dotnet add package Moq --version 4.20.72
dotnet add package FluentAssertions --version 6.12.2
dotnet add package Microsoft.AspNetCore.Mvc.Testing --version 10.0.2
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 10.0.2
```

---

### Step 3: Create Test Base Classes

#### File: `Domain.Tests/TestBase.cs`

```csharp
namespace TaskManagement.Domain.Tests;

/// <summary>
/// Base class for domain tests.
/// </summary>
public abstract class TestBase
{
    protected TestBase()
    {
        // Common test setup
    }
}
```

---

#### File: `Application.Tests/TestBase.cs`

```csharp
using Moq;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests;

/// <summary>
/// Base class for application service tests.
/// </summary>
public abstract class TestBase
{
    protected Mock<IUnitOfWork> UnitOfWorkMock { get; }

    protected TestBase()
    {
        UnitOfWorkMock = new Mock<IUnitOfWork>();
    }

    protected void VerifyNoOtherCalls()
    {
        UnitOfWorkMock.VerifyNoOtherCalls();
    }
}
```

---

#### File: `Integration.Tests/TestBase.cs`

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Integration.Tests;

/// <summary>
/// Base class for integration tests.
/// </summary>
public abstract class TestBase : IDisposable
{
    protected WebApplicationFactory<Program> Factory { get; }
    protected HttpClient Client { get; }

    protected TestBase()
    {
        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove real DbContext
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<TaskManagementDbContext>));

                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add InMemory DbContext
                    services.AddDbContext<TaskManagementDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb");
                    });
                });
            });

        Client = Factory.CreateClient();
    }

    public void Dispose()
    {
        Client?.Dispose();
        Factory?.Dispose();
    }
}
```

---

### Step 4: Create First Smoke Tests

#### File: `Domain.Tests/ValueObjects/EmailTests.cs`

```csharp
using FluentAssertions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Tests.ValueObjects;

public class EmailTests : TestBase
{
    [Fact]
    public void Create_WithValidEmail_ShouldSucceed()
    {
        // Arrange
        var emailString = "test@example.com";

        // Act
        var email = new Email(emailString);

        // Assert
        email.Value.Should().Be(emailString.ToLower());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("invalid")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    public void Create_WithInvalidEmail_ShouldThrowException(string invalidEmail)
    {
        // Act
        Action act = () => new Email(invalidEmail);

        // Assert
        act.Should().Throw<ArgumentException>();
    }
}
```

---

#### File: `Application.Tests/Services/AuthServiceTests.cs`

```csharp
using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Services;

public class AuthServiceTests : TestBase
{
    private readonly AuthService _sut;
    private readonly Mock<IUserRepository> _userRepositoryMock;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        UnitOfWorkMock.Setup(x => x.Users).Returns(_userRepositoryMock.Object);
        _sut = new AuthService(UnitOfWorkMock.Object);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnUser()
    {
        // Arrange
        var password = "Test1234";
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        var user = User.Create("test@example.com", hashedPassword, "Test", "User");

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User> { user });

        var dto = new LoginDto("test@example.com", password);

        // Act
        var result = await _sut.LoginAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Email.Value.Should().Be("test@example.com");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldThrowException()
    {
        // Arrange
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("CorrectPassword");
        var user = User.Create("test@example.com", hashedPassword, "Test", "User");

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User> { user });

        var dto = new LoginDto("test@example.com", "WrongPassword");

        // Act
        Func<Task> act = async () => await _sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
```

---

#### File: `Integration.Tests/GraphQL/MutationTests.cs`

```csharp
using FluentAssertions;

namespace TaskManagement.Integration.Tests.GraphQL;

public class MutationTests : TestBase
{
    [Fact]
    public async Task GraphQL_Endpoint_ShouldBeAccessible()
    {
        // Arrange
        var query = new
        {
            query = "{ __schema { types { name } } }"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/graphql", query);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
    }
}
```

---

### Step 5: Run Tests

```powershell
cd C:\ze_courses\TaskManagementApp\backend
dotnet test
```

Expected output:

```
Starting test execution, please wait...
Passed! - Failed: 0, Passed: 4, Skipped: 0, Total: 4
```

---

## Acceptance Criteria

### Must Have:

**Test Projects Created (3)**:

- [ ] TaskManagement.Domain.Tests
- [ ] TaskManagement.Application.Tests
- [ ] TaskManagement.Integration.Tests

**NuGet Packages Installed**:

- [ ] xUnit (comes with project template)
- [ ] Moq (for mocking)
- [ ] FluentAssertions (for readable assertions)
- [ ] Microsoft.EntityFrameworkCore.InMemory (for integration tests)
- [ ] Microsoft.AspNetCore.Mvc.Testing (for integration tests)

**Test Base Classes Created (3)**:

- [ ] Domain.Tests/TestBase.cs
- [ ] Application.Tests/TestBase.cs
- [ ] Integration.Tests/TestBase.cs

**Smoke Tests Written (3 minimum)**:

- [ ] Domain test: Email value object validation
- [ ] Application test: AuthService login
- [ ] Integration test: GraphQL endpoint accessible

**Build & Tests Pass**:

- [ ] `dotnet build` succeeds (0 errors)
- [ ] `dotnet test` runs successfully
- [ ] All smoke tests pass (green)

**Solution Updated**:

- [ ] All 3 test projects added to .slnx file
- [ ] Project references configured correctly

---

## Files Summary

### To Create:

**Test Projects (3)**:

- TaskManagement.Domain.Tests/
- TaskManagement.Application.Tests/
- TaskManagement.Integration.Tests/

**Base Classes (3)**:

- Domain.Tests/TestBase.cs
- Application.Tests/TestBase.cs
- Integration.Tests/TestBase.cs

**Smoke Tests (3)**:

- Domain.Tests/ValueObjects/EmailTests.cs
- Application.Tests/Services/AuthServiceTests.cs
- Integration.Tests/GraphQL/MutationTests.cs

**Total**: 3 projects, 6 files

---

## Success Criteria

After completing this task:

1. ✅ Testing infrastructure is set up
2. ✅ Can run `dotnet test` successfully
3. ✅ All smoke tests pass
4. ✅ Ready to write comprehensive tests in Task 2.2

---

## Time Estimate

**2-3 hours** broken down as:

- 0.5h create test projects and add packages
- 0.5h create test base classes
- 1h write smoke tests
- 0.5h troubleshoot and verify setup
- 0.5h buffer for issues

---

## Notes

- Use **InMemory database** for integration tests (fast, no SQL Server needed)
- Use **Moq** for mocking dependencies (industry standard)
- Use **FluentAssertions** for readable test assertions
- Follow **AAA pattern**: Arrange, Act, Assert
- One assert per test (ideally)

---

## Next Steps

After Task 2.1 is complete:

- Task 2.2: Domain entity tests (User, Project, Task, Comment)
- Task 2.3: Service layer tests (ProjectService, TaskService, AuthService)
- Task 2.4: Repository tests
- Task 2.5: Integration tests for GraphQL mutations/queries
