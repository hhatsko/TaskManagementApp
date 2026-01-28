using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.API;
using TaskManagement.Infrastructure.Models;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

[Collection("Integration Tests")]
public class ProjectMutationTests : TestBase
{
    public ProjectMutationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    // Create Tests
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
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("createProject").GetProperty("name").GetString()
            .Should().Be("Test Project");

        var projectId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("id").ToString());

        // Verify database persistence
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);

        project.Should().NotBeNull();
        project!.Name.Should().Be("Test Project");
        project.Description.Should().Be("Test Description");
    }

    [Fact]
    public async Task CreateProject_ShouldSetOwner_ToCurrentUser()
    {
        // Arrange
        var token = await GetAuthTokenAsync("projectowner@test.com", "Password123!");
        var mutation = @"
            mutation {
                createProject(input: {
                    name: ""Owner Test Project""
                    description: ""Description""
                }) {
                    id
                    ownerId
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);
        var projectId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("id").ToString());
        var ownerId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("ownerId").ToString());

        // Assert - Verify owner is the authenticated user
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);
        var user = await context.Users.FirstAsync(u => u.Email.Value == "projectowner@test.com");

        project.Should().NotBeNull();
        project!.OwnerId.Should().Be(user.Id);
        ownerId.Should().Be(user.Id);
    }

    [Fact]
    public async Task CreateProject_ShouldReturnError_WhenNotAuthenticated()
    {
        // Arrange
        var mutation = @"
            mutation {
                createProject(input: {
                    name: ""Unauthenticated Project""
                    description: ""Should fail""
                }) {
                    id
                }
            }";

        // Act - No token provided
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task CreateProject_ShouldReturnError_WhenValidationFails()
    {
        // Arrange
        var token = await GetAuthTokenAsync("validation@test.com", "Password123!");
        var mutation = @"
            mutation {
                createProject(input: {
                    name: """"
                    description: ""Empty name should fail""
                }) {
                    id
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("name");
    }

    // Update Tests
    [Fact]
    public async Task UpdateProject_ShouldPersist_WhenOwner()
    {
        // Arrange
        var token = await GetAuthTokenAsync("updateowner@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Original Name", "Original Description", token);

        var mutation = $@"
            mutation {{
                updateProject(id: {projectId}, input: {{
                    name: ""Updated Name""
                    description: ""Updated Description""
                }}) {{
                    id
                    name
                    description
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("updateProject").GetProperty("name").GetString()
            .Should().Be("Updated Name");

        // Verify database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);

        project.Should().NotBeNull();
        project!.Name.Should().Be("Updated Name");
        project.Description.Should().Be("Updated Description");
    }

    [Fact]
    public async Task UpdateProject_ShouldReturnError_WhenNotOwner()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("updateowner2@test.com", "Password123!");
        var memberToken = await GetAuthTokenAsync("member@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);

        var mutation = $@"
            mutation {{
                updateProject(id: {projectId}, input: {{
                    name: ""Unauthorized Update""
                    description: ""Should fail""
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, memberToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task UpdateProject_ShouldReturnError_WhenNotAuthenticated()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("updateowner3@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);

        var mutation = $@"
            mutation {{
                updateProject(id: {projectId}, input: {{
                    name: ""Updated""
                    description: ""Updated""
                }}) {{
                    id
                }}
            }}";

        // Act - No token
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task UpdateProject_ShouldReturnError_WhenProjectNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync("notfound@test.com", "Password123!");
        var mutation = @"
            mutation {
                updateProject(id: 999999, input: {
                    name: ""Updated""
                    description: ""Updated""
                }) {
                    id
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("not found");
    }

    // Delete Tests
    [Fact]
    public async Task DeleteProject_ShouldRemove_WhenOwner()
    {
        // Arrange
        var token = await GetAuthTokenAsync("deleteowner@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project to Delete", "Description", token);

        var mutation = $@"
            mutation {{
                deleteProject(id: {projectId})
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();

        // Verify database - project should be deleted
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);

        project.Should().BeNull();
    }

    [Fact]
    public async Task DeleteProject_ShouldReturnError_WhenNotOwner()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("deleteowner2@test.com", "Password123!");
        var memberToken = await GetAuthTokenAsync("deletemember@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);

        var mutation = $@"
            mutation {{
                deleteProject(id: {projectId})
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, memberToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task DeleteProject_ShouldCascadeDelete_Tasks()
    {
        // Arrange
        var token = await GetAuthTokenAsync("cascadedelete@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project with Tasks", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Task 1", "Description", token);

        var mutation = $@"
            mutation {{
                deleteProject(id: {projectId})
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();

        // Verify both project and task are deleted
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);
        var task = await context.Tasks.FindAsync(taskId);

        project.Should().BeNull();
        task.Should().BeNull();
    }

    // Query Tests
    [Fact]
    public async Task GetProjects_ShouldReturnUserProjects_WhenAuthenticated()
    {
        // Arrange
        var token = await GetAuthTokenAsync("getprojects@test.com", "Password123!");
        await CreateProjectAsync("Project 1", "Description 1", token);
        await CreateProjectAsync("Project 2", "Description 2", token);

        var query = @"
            query {
                projects {
                    name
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
    public async Task GetProject_ShouldReturnDetails_WhenMember()
    {
        // Arrange
        var token = await GetAuthTokenAsync("getproject@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Detailed Project", "Detailed Description", token);

        var query = $@"
            query {{
                project(id: {projectId}) {{
                    id
                    name
                    description
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("project").GetProperty("name").GetString()
            .Should().Be("Detailed Project");
    }

    [Fact]
    public async Task GetProject_ShouldReturnError_WhenNotMember()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("projectowner99@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("otheruser@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Private Project", "Description", ownerToken);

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
}
