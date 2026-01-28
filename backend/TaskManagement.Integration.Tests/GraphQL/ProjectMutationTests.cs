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
        var email = UniqueEmail("owner");
        var projectName = UniqueName("Test Project");
        var projectDesc = UniqueDescription("Test Description");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var mutation = $@"
            mutation {{
                createProject(input: {{
                    name: ""{projectName}""
                    description: ""{projectDesc}""
                }}) {{
                    id
                    name
                    description
                    ownerId
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("createProject").GetProperty("name").GetString()
            .Should().Be(projectName);

        var projectId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("id").ToString());

        // Verify database persistence
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);

        project.Should().NotBeNull();
        project!.Name.Should().Be(projectName);
        project.Description.Should().Be(projectDesc);
    }

    [Fact]
    public async Task CreateProject_ShouldSetOwner_ToCurrentUser()
    {
        // Arrange
        var email = UniqueEmail("projectowner");
        var projectName = UniqueName("Owner Test Project");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var mutation = $@"
            mutation {{
                createProject(input: {{
                    name: ""{projectName}""
                    description: ""Description""
                }}) {{
                    id
                    ownerId
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);
        var projectId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("id").ToString());
        var ownerId = int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("ownerId").ToString());

        // Assert - Verify owner is the authenticated user
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var project = await context.Projects.FindAsync(projectId);
        var user = await context.Users.FirstAsync(u => u.Email.Value == email);

        project.Should().NotBeNull();
        project!.OwnerId.Should().Be(user.Id);
        ownerId.Should().Be(user.Id);
    }

    [Fact]
    public async Task CreateProject_ShouldReturnError_WhenNotAuthenticated()
    {
        // Arrange
        var projectName = UniqueName("Unauthenticated Project");
        var mutation = $@"
            mutation {{
                createProject(input: {{
                    name: ""{projectName}""
                    description: ""Should fail""
                }}) {{
                    id
                }}
            }}";

        // Act - No token provided
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task CreateProject_ShouldReturnError_WhenValidationFails()
    {
        // Arrange
        var email = UniqueEmail("validation");
        var token = await GetAuthTokenAsync(email, "Password123!");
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
        var email = UniqueEmail("updateowner");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Original Name"), UniqueDescription("Original Description"), token);

        var mutation = $@"
            mutation {{
                updateProject(input: {{
                    id: {projectId}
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
        var ownerEmail = UniqueEmail("updateowner2");
        var memberEmail = UniqueEmail("member");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var memberToken = await GetAuthTokenAsync(memberEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);

        var mutation = $@"
            mutation {{
                updateProject(input: {{
                    id: {projectId}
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
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task UpdateProject_ShouldReturnError_WhenNotAuthenticated()
    {
        // Arrange
        var ownerEmail = UniqueEmail("updateowner3");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);

        var mutation = $@"
            mutation {{
                updateProject(input: {{
                    id: {projectId}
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
            .Should().Contain("authorized");
    }

    [Fact]
    public async Task UpdateProject_ShouldReturnError_WhenProjectNotFound()
    {
        // Arrange
        var email = UniqueEmail("notfound");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var mutation = @"
            mutation {
                updateProject(input: {
                    id: 999999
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
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("not found") || msg.Contains("Error") || msg.Contains("exist"));
    }

    // Delete Tests
    [Fact]
    public async Task DeleteProject_ShouldRemove_WhenOwner()
    {
        // Arrange
        var email = UniqueEmail("deleteowner");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project to Delete"), UniqueDescription("Description"), token);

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
        var ownerEmail = UniqueEmail("deleteowner2");
        var memberEmail = UniqueEmail("deletemember");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var memberToken = await GetAuthTokenAsync(memberEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);

        var mutation = $@"
            mutation {{
                deleteProject(id: {projectId})
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, memberToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task DeleteProject_ShouldCascadeDelete_Tasks()
    {
        // Arrange
        var email = UniqueEmail("cascadedelete");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project with Tasks"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Task 1"), UniqueDescription("Description"), token);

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
        var email = UniqueEmail("getprojects");
        var token = await GetAuthTokenAsync(email, "Password123!");
        await CreateProjectAsync(UniqueName("Project 1"), UniqueDescription("Description 1"), token);
        await CreateProjectAsync(UniqueName("Project 2"), UniqueDescription("Description 2"), token);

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
        var email = UniqueEmail("getproject");
        var projectName = UniqueName("Detailed Project");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(projectName, UniqueDescription("Detailed Description"), token);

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
            .Should().Be(projectName);
    }

    [Fact]
    public async Task GetProject_ShouldReturnError_WhenNotMember()
    {
        // Arrange
        var ownerEmail = UniqueEmail("projectowner99");
        var otherEmail = UniqueEmail("otheruser");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Private Project"), UniqueDescription("Description"), ownerToken);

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
}
