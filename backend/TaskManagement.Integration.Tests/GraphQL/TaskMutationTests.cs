using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Infrastructure.Models;
using TaskManagementClientNS;

namespace TaskManagement.Integration.Tests.GraphQL
{
    [Collection("Integration Tests")]
    public class TaskMutationTests : TestBase
    {
        private readonly ITaskManagementClient _client;

        public TaskMutationTests(CustomWebApplicationFactory factory)
            : base(factory)
        {
            _client = factory.Services.GetRequiredService<ITaskManagementClient>();
        }

        // Create Tests
        [Fact]
        public async Task CreateTask_ShouldPersist_WhenAuthorized()
        {
            // Arrange
            var email = UniqueEmail("taskowner");
            var taskTitle = UniqueName("Test Task");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                token
            );
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .CreateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateTaskInput
                    {
                        ProjectId = projectId,
                        Title = taskTitle,
                        Description = "Test Description",
                        Priority = "HIGH",
                    }
                );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var task = result.Data?.CreateTask;
            task.Should().NotBeNull();
            task!.Title.Should().Be(taskTitle);

            // Verify database
            using (var scope = Factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
                var dbTask = await context.Tasks.FindAsync(task.Id);
                dbTask.Should().NotBeNull();
                dbTask!.Title.Should().Be(taskTitle);
            }
        }

        [Fact]
        public async Task CreateTask_ShouldReturnError_WhenProjectNotFound()
        {
            // Arrange
            var email = UniqueEmail("taskuser");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .CreateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateTaskInput
                    {
                        ProjectId = 999999,
                        Title = "Task",
                        Description = "Description",
                        Priority = "MEDIUM",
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

        [Fact]
        public async Task CreateTask_ShouldReturnError_WhenNotAuthorized()
        {
            // Arrange
            var ownerEmail = UniqueEmail("taskowner2");
            var otherEmail = UniqueEmail("othertaskuser");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );
            var httpClient = CreateAuthHttpClient(otherToken);

            // Act
            var result = await _client
                .CreateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new CreateTaskInput
                    {
                        ProjectId = projectId,
                        Title = "Unauthorized Task",
                        Description = "Should fail",
                        Priority = "LOW",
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
        public async Task UpdateTask_ShouldPersist_WhenAuthorized()
        {
            // Arrange
            var email = UniqueEmail("taskupdater");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                token
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Original Title"),
                UniqueDescription("Original Description"),
                token
            );
            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .UpdateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateTaskInput
                    {
                        Id = taskId,
                        Title = "Updated Title",
                        Description = "Updated Description",
                        Priority = "CRITICAL",
                    }
                );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var task = result.Data?.UpdateTask;
            task.Should().NotBeNull();
            task!.Title.Should().Be("Updated Title");

            // Verify database
            using (var scope = Factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
                var dbTask = await context.Tasks.FindAsync(taskId);
                dbTask.Should().NotBeNull();
                dbTask!.Title.Should().Be("Updated Title");
            }
        }

        [Fact]
        public async Task UpdateTask_ShouldReturnError_WhenNotAuthorized()
        {
            // Arrange
            var ownerEmail = UniqueEmail("taskowner3");
            var otherEmail = UniqueEmail("otheruser2");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Task"),
                UniqueDescription("Description"),
                ownerToken
            );

            var httpClient = CreateAuthHttpClient(otherToken);

            // Act
            var result = await _client
                .UpdateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateTaskInput
                    {
                        Id = taskId,
                        Title = "Unauthorized Update",
                        Description = "Should fail",
                        Priority = "HIGH",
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
        public async Task UpdateTask_ShouldReturnError_WhenTaskNotFound()
        {
            // Arrange
            var email = UniqueEmail("tasknotfound");
            var token = await GetAuthTokenAsync(email, "Password123!");

            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .UpdateTask.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateTaskInput
                    {
                        Id = 999999,
                        Title = "Updated",
                        Description = "Updated",
                        Priority = "MEDIUM",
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

        // Status Update Tests
        [Fact]
        public async Task UpdateTaskStatus_ShouldPersist_WhenValidTransition()
        {
            // Arrange
            var email = UniqueEmail("taskstatus2");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                token
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Task"),
                UniqueDescription("Description"),
                token
            );

            var httpClient = CreateAuthHttpClient(token);

            // Act
            var result = await _client
                .UpdateTaskStatus.WithHttpClient(httpClient)
                .ExecuteAsync(
                    new UpdateTaskStatusInput { TaskId = taskId, NewStatus = "InProgress" }
                );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var task = result.Data?.UpdateTaskStatus;
            task.Should().NotBeNull();
            task!.Status.Should().Be("InProgress");

            // Verify database
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var dbTask = await context.Tasks.FindAsync(taskId);
            dbTask.Should().NotBeNull();
            dbTask!.Status.ToString().Should().Be("InProgress");
        }

        [Fact]
        public async Task UpdateTaskStatus_ShouldReturnError_WhenInvalidTransition()
        {
            // Arrange
            var email = UniqueEmail("invalidtransition");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                token
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Task"),
                UniqueDescription("Description"),
                token
            );

            // First move to InProgress
            var result1 = await _client
                .UpdateTaskStatus.WithHttpClient(CreateAuthHttpClient(token))
                .ExecuteAsync(
                    new UpdateTaskStatusInput { TaskId = taskId, NewStatus = "InProgress" }
                );
            result1.Errors.Should().BeNullOrEmpty();

            // Then move to Done
            var result2 = await _client
                .UpdateTaskStatus.WithHttpClient(CreateAuthHttpClient(token))
                .ExecuteAsync(new UpdateTaskStatusInput { TaskId = taskId, NewStatus = "Done" });
            result2.Errors.Should().BeNullOrEmpty();

            // Try to move back to Todo (should fail for non-admin)
            var result3 = await _client
                .UpdateTaskStatus.WithHttpClient(CreateAuthHttpClient(token))
                .ExecuteAsync(new UpdateTaskStatusInput { TaskId = taskId, NewStatus = "Todo" });

            // Assert
            result3.Errors.Should().NotBeNullOrEmpty();
            var errorMsg = result3.Errors![0].Message;
            errorMsg
                .Should()
                .Contain("Cannot move task from")
                .And.Contain("Only admins can move tasks backwards");
        }
    }
}
