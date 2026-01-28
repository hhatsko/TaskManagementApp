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
        var token = await GetAuthTokenAsync("queryprojects@test.com", "Password123!");
        await CreateProjectAsync("Query Project 1", "Description 1", token);
        await CreateProjectAsync("Query Project 2", "Description 2", token);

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
        var token = await GetAuthTokenAsync("noprojects@test.com", "Password123!");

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
        var token = await GetAuthTokenAsync("projectdetails@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Detailed Query Project", "Query Description", token);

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
            .Should().Be("Detailed Query Project");
        response.GetProperty("data").GetProperty("project").GetProperty("description").GetString()
            .Should().Be("Query Description");
    }

    [Fact]
    public async Task GetProject_ShouldReturnError_WhenNotMember()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("queryowner@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("queryother@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Private Query Project", "Description", ownerToken);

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
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task GetProject_ShouldIncludeTasks_WhenRequested()
    {
        // Arrange
        var token = await GetAuthTokenAsync("projectwithtasks@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project with Tasks", "Description", token);
        await CreateTaskAsync(projectId, "Task 1", "Description 1", token);
        await CreateTaskAsync(projectId, "Task 2", "Description 2", token);

        var query = $@"
            query {{
                project(id: {projectId}) {{
                    id
                    name
                    tasks {{
                        title
                    }}
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var tasks = response.GetProperty("data").GetProperty("project").GetProperty("tasks");
        tasks.GetArrayLength().Should().BeGreaterOrEqualTo(2);
    }

    // Task Queries
    [Fact]
    public async Task GetTask_ShouldReturnDetails_WhenAuthorized()
    {
        // Arrange
        var token = await GetAuthTokenAsync("querytask@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Query Task Title", "Query Task Description", token);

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
            .Should().Be("Query Task Title");
        response.GetProperty("data").GetProperty("task").GetProperty("description").GetString()
            .Should().Be("Query Task Description");
    }

    [Fact]
    public async Task GetTask_ShouldReturnError_WhenNotAuthorized()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("taskqueryowner@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("taskqueryother@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);
        var taskId = await CreateTaskAsync(projectId, "Private Task", "Description", ownerToken);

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
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task GetProjectTasks_ShouldReturnAll_WhenMember()
    {
        // Arrange
        var token = await GetAuthTokenAsync("querytasks@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        await CreateTaskAsync(projectId, "Query Task 1", "Description 1", token);
        await CreateTaskAsync(projectId, "Query Task 2", "Description 2", token);
        await CreateTaskAsync(projectId, "Query Task 3", "Description 3", token);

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
        var email = "currentuser@test.com";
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
            .Should().Contain("Unauthorized");
    }
}
