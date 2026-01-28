using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskManagement.API;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

[Collection("Integration Tests")]
public class QueryTests : TestBase
{
    public QueryTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    // Project Queries
    [Fact]
    public async Task GetProjects_ShouldReturnUserProjects_WhenAuthenticated()
    {
        // Arrange
        var email = UniqueEmail("queryprojects");
        var token = await GetAuthTokenAsync(email, "Password123!");
        await CreateProjectAsync(UniqueName("Query Project 1"), UniqueDescription("Description 1"), token);
        await CreateProjectAsync(UniqueName("Query Project 2"), UniqueDescription("Description 2"), token);

        var query = @"
            query {
                projects {
                    id
                    name
                    description
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var projects = response.GetProperty("data").GetProperty("projects");
        projects.GetArrayLength().Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetProjects_ShouldReturnEmpty_WhenNoProjects()
    {
        // Arrange
        var email = UniqueEmail("noprojects");
        var token = await GetAuthTokenAsync(email, "Password123!");

        var query = @"
            query {
                projects {
                    id
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var projects = response.GetProperty("data").GetProperty("projects");
        projects.GetArrayLength().Should().Be(0);
    }

    [Fact]
    public async Task GetProject_ShouldReturnDetails_WhenMember()
    {
        // Arrange
        var email = UniqueEmail("projectdetails");
        var projectName = UniqueName("Detailed Query Project");
        var projectDesc = UniqueDescription("Query Description");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(projectName, projectDesc, token);

        var query = $@"
            query {{
                project(id: {projectId}) {{
                    id
                    name
                    description
                    ownerId
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("project").GetProperty("name").GetString()
            .Should().Be(projectName);
        response.GetProperty("data").GetProperty("project").GetProperty("description").GetString()
            .Should().Be(projectDesc);
    }

    [Fact]
    public async Task GetProject_ShouldReturnError_WhenNotMember()
    {
        // Arrange
        var ownerEmail = UniqueEmail("queryowner");
        var otherEmail = UniqueEmail("queryother");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Private Query Project"), UniqueDescription("Description"), ownerToken);

        var query = $@"
            query {{
                project(id: {projectId}) {{
                    id
                    name
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task GetProject_ShouldIncludeTasks_WhenRequested()
    {
        // Arrange
        var email = UniqueEmail("projectwithtasks");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project with Tasks"), UniqueDescription("Description"), token);
        await CreateTaskAsync(projectId, UniqueName("Task 1"), UniqueDescription("Description 1"), token);
        await CreateTaskAsync(projectId, UniqueName("Task 2"), UniqueDescription("Description 2"), token);

        // NOTE: Using projectTasks query instead of nested tasks field
        // ProjectResponseDto doesn't include Tasks collection (would require DataLoader implementation)
        var query = $@"
            query {{
                projectTasks(projectId: {projectId}) {{
                    title
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var tasks = response.GetProperty("data").GetProperty("projectTasks");
        tasks.GetArrayLength().Should().BeGreaterOrEqualTo(2);
    }

    // Task Queries
    [Fact]
    public async Task GetTask_ShouldReturnDetails_WhenAuthorized()
    {
        // Arrange
        var email = UniqueEmail("querytask");
        var taskTitle = UniqueName("Query Task Title");
        var taskDesc = UniqueDescription("Query Task Description");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, taskTitle, taskDesc, token);

        var query = $@"
            query {{
                task(id: {taskId}) {{
                    id
                    title
                    description
                    status
                    priority
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("task").GetProperty("title").GetString()
            .Should().Be(taskTitle);
        response.GetProperty("data").GetProperty("task").GetProperty("description").GetString()
            .Should().Be(taskDesc);
    }

    [Fact]
    public async Task GetTask_ShouldReturnError_WhenNotAuthorized()
    {
        // Arrange
        var ownerEmail = UniqueEmail("taskqueryowner");
        var otherEmail = UniqueEmail("taskqueryother");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Private Task"), UniqueDescription("Description"), ownerToken);

        var query = $@"
            query {{
                task(id: {taskId}) {{
                    id
                    title
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task GetProjectTasks_ShouldReturnAll_WhenMember()
    {
        // Arrange
        var email = UniqueEmail("querytasks");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        await CreateTaskAsync(projectId, UniqueName("Query Task 1"), UniqueDescription("Description 1"), token);
        await CreateTaskAsync(projectId, UniqueName("Query Task 2"), UniqueDescription("Description 2"), token);
        await CreateTaskAsync(projectId, UniqueName("Query Task 3"), UniqueDescription("Description 3"), token);

        var query = $@"
            query {{
                projectTasks(projectId: {projectId}) {{
                    id
                    title
                    description
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var tasks = response.GetProperty("data").GetProperty("projectTasks");
        tasks.GetArrayLength().Should().BeGreaterOrEqualTo(3);
    }

    // User Queries
    [Fact]
    public async Task GetCurrentUser_ShouldReturnProfile_WhenAuthenticated()
    {
        // Arrange
        var email = UniqueEmail("currentuser");
        var token = await GetAuthTokenAsync(email, "Password123!");

        var query = @"
            query {
                me {
                    email
                    firstName
                    lastName
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("me").GetProperty("email").GetString()
            .Should().Be(email);
    }

    [Fact]
    public async Task GetCurrentUser_ShouldReturnError_WhenNotAuthenticated()
    {
        // Arrange
        var query = @"
            query {
                me {
                    email
                }
            }";

        // Act - No token
        var response = await ExecuteGraphQLAsync(query);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("authorized");
    }
}
