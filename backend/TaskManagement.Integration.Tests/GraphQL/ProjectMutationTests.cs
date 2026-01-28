using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Infrastructure.Models;
using TaskManagementClientNS;

namespace TaskManagement.Integration.Tests.GraphQL
{
    [Collection("Integration Tests")]
    public class ProjectMutationTests : TestBase
    {
        private readonly ITaskManagementClient _client;

        public ProjectMutationTests(CustomWebApplicationFactory factory)
            : base(factory)
        {
            _client = factory.Services.GetRequiredService<ITaskManagementClient>();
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
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .CreateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateProjectInput { Name = projectName, Description = projectDesc }
                );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var project = result.Data?.CreateProject;
            project.Should().NotBeNull();
            project!.Name.Should().Be(projectName);
            project.Description.Should().Be(projectDesc);

            var projectId = project.Id;

            // Verify database persistence
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbProject = await context.Projects.FindAsync(projectId);
            dbProject.Should().NotBeNull();
            dbProject!.Name.Should().Be(projectName);
            dbProject.Description.Should().Be(projectDesc);
        }

        [Fact]
        public async Task CreateProject_ShouldSetOwner_ToCurrentUser()
        {
            // Arrange
            var email = UniqueEmail("projectowner");
            var projectName = UniqueName("Owner Test Project");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .CreateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateProjectInput { Name = projectName, Description = "Description" }
                );

            // Assert - Verify owner is the authenticated user
            result.Errors.Should().BeNullOrEmpty();
            var project = result.Data?.CreateProject;
            project.Should().NotBeNull();

            var projectId = project!.Id;

            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbProject = await context.Projects.FindAsync(projectId);
            var user = await context.Users.FirstAsync(u => u.Email.Value == email);

            dbProject.Should().NotBeNull();
            dbProject!.OwnerId.Should().Be(user.Id);
        }

        [Fact]
        public async Task CreateProject_ShouldReturnError_WhenNotAuthenticated()
        {
            // Arrange
            var projectName = UniqueName("Unauthenticated Project");
            // Act - No token provided
            var result = await _client.CreateProject.ExecuteAsync(
                new CreateProjectInput { Name = projectName, Description = "Should fail" }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            var errorMsg = result.Errors![0].Message;
            errorMsg
                .Should()
                .Match(msg =>
                    msg.Contains("Unauthorized")
                    || msg.Contains("authorized")
                    || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task CreateProject_ShouldReturnError_WhenValidationFails()
        {
            // Arrange
            var email = UniqueEmail("validation");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .CreateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateProjectInput { Name = "", Description = "Empty name should fail" }
                );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result.Errors![0].Message.Should().Contain("name");
        }

        // Update Tests
        [Fact]
        public async Task UpdateProject_ShouldPersist_WhenOwner()
        {
            // Arrange
            var email = UniqueEmail("updateowner");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Original Name"),
                UniqueDescription("Original Description"),
                token
            );
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .UpdateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateProjectInput
                    {
                        Id = projectId,
                        Name = "Updated Name",
                        Description = "Updated Description",
                    }
                );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var project = result.Data?.UpdateProject;
            project.Should().NotBeNull();
            project!.Name.Should().Be("Updated Name");
            project.Description.Should().Be("Updated Description");

            // Verify database
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbProject = await context.Projects.FindAsync(projectId);
            dbProject.Should().NotBeNull();
            dbProject!.Name.Should().Be("Updated Name");
            dbProject.Description.Should().Be("Updated Description");
        }

        [Fact]
        public async Task UpdateProject_ShouldReturnError_WhenNotOwner()
        {
            // Arrange
            var ownerEmail = UniqueEmail("updateowner2");
            var memberEmail = UniqueEmail("member");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var memberToken = await GetAuthTokenAsync(memberEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );

            var httpClient = CreateAuthHttpClient(memberToken);

            // Act
            var result = await _client
                .UpdateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateProjectInput
                    {
                        Id = projectId,
                        Name = "Unauthorized Update",
                        Description = "Should fail",
                    }
                );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            var errorMsg = result.Errors![0].Message;
            errorMsg
                .Should()
                .Match(msg =>
                    msg.Contains("Unauthorized")
                    || msg.Contains("authorized")
                    || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task UpdateProject_ShouldReturnError_WhenNotAuthenticated()
        {
            // Arrange
            var ownerEmail = UniqueEmail("updateowner3");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );

            // Act - No token
            var result = await _client.UpdateProject.ExecuteAsync(
                new UpdateProjectInput
                {
                    Id = projectId,
                    Name = "Updated",
                    Description = "Updated",
                }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result.Errors![0].Message.Should().Contain("authorized");
        }

        [Fact]
        public async Task UpdateProject_ShouldReturnError_WhenProjectNotFound()
        {
            // Arrange
            var email = UniqueEmail("notfound");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .UpdateProject.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateProjectInput
                    {
                        Id = 999999,
                        Name = "Updated",
                        Description = "Updated",
                    }
                );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            var errorMsg = result.Errors![0].Message;
            errorMsg
                .Should()
                .Match(msg =>
                    msg.Contains("not found") || msg.Contains("Error") || msg.Contains("exist")
                );
        }

        // Delete Tests
        [Fact]
        public async Task DeleteProject_ShouldRemove_WhenOwner()
        {
            // Arrange
            var email = UniqueEmail("deleteowner");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project to Delete"),
                UniqueDescription("Description"),
                token
            );

            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .DeleteProject.WithHttpClient(httpClient)
                .ExecuteAsync(projectId);

            // Assert
            result.Errors.Should().BeNullOrEmpty();

            // Verify database - project should be deleted
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbProject = await context.Projects.FindAsync(projectId);
            dbProject.Should().BeNull();
        }

        [Fact]
        public async Task DeleteProject_ShouldReturnError_WhenNotOwner()
        {
            // Arrange
            var ownerEmail = UniqueEmail("deleteowner2");
            var memberEmail = UniqueEmail("deletemember");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var memberToken = await GetAuthTokenAsync(memberEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );

            var httpClient = CreateAuthHttpClient(memberToken);

            // Act
            var result = await _client
                .DeleteProject.WithHttpClient(httpClient)
                .ExecuteAsync(projectId);

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            var errorMsg = result.Errors![0].Message;
            errorMsg
                .Should()
                .Match(msg =>
                    msg.Contains("Unauthorized")
                    || msg.Contains("authorized")
                    || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task DeleteProject_ShouldCascadeDelete_Tasks()
        {
            // Arrange
            var email = UniqueEmail("cascadedelete");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project with Tasks"),
                UniqueDescription("Description"),
                token
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Task 1"),
                UniqueDescription("Description"),
                token
            );

            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .DeleteProject.WithHttpClient(httpClient)
                .ExecuteAsync(projectId);

            // Assert
            result.Errors.Should().BeNullOrEmpty();

            // Verify both project and task are deleted
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbProject = await context.Projects.FindAsync(projectId);
            var dbTask = await context.Tasks.FindAsync(taskId);

            dbProject.Should().BeNull();
            dbTask.Should().BeNull();
        }
    }
}
