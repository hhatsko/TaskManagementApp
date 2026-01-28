using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.API;
using TaskManagement.Infrastructure.Models;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

[Collection("Integration Tests")]
public class TaskMutationTests : TestBase
{
    public TaskMutationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    // Create Tests
    [Fact]
    public async Task CreateTask_ShouldPersist_WhenAuthorized()
    {
        // Arrange
        var token = await GetAuthTokenAsync("taskowner@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""Test Task""
                    description: ""Test Description""
                    priority: HIGH
                }}) {{
                    id
                    title
                    description
                    priority
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("createTask").GetProperty("title").GetString()
            .Should().Be("Test Task");

        var taskId = int.Parse(response.GetProperty("data").GetProperty("createTask").GetProperty("id").ToString());

        // Verify database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var task = await context.Tasks.FindAsync(taskId);

        task.Should().NotBeNull();
        task!.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task CreateTask_ShouldReturnError_WhenProjectNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync("taskuser@test.com", "Password123!");

        var mutation = @"
            mutation {
                createTask(input: {
                    projectId: 999999
                    title: ""Task""
                    description: ""Description""
                    priority: MEDIUM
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

    [Fact]
    public async Task CreateTask_ShouldReturnError_WhenNotAuthorized()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("taskowner2@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("othertaskuser@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""Unauthorized Task""
                    description: ""Should fail""
                    priority: LOW
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task CreateTask_ShouldSetDefaultStatus_ToDo()
    {
        // Arrange
        var token = await GetAuthTokenAsync("taskstatus@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""New Task""
                    description: ""Description""
                    priority: MEDIUM
                }}) {{
                    id
                    status
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        var status = int.Parse(response.GetProperty("data").GetProperty("createTask").GetProperty("status").ToString());
        status.Should().Be(0); // Todo = 0
    }

    // Update Tests
    [Fact]
    public async Task UpdateTask_ShouldPersist_WhenAuthorized()
    {
        // Arrange
        var token = await GetAuthTokenAsync("updatetask@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Original Title", "Original Description", token);

        var mutation = $@"
            mutation {{
                updateTask(id: {taskId}, input: {{
                    title: ""Updated Title""
                    description: ""Updated Description""
                    priority: CRITICAL
                }}) {{
                    id
                    title
                    description
                    priority
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("updateTask").GetProperty("title").GetString()
            .Should().Be("Updated Title");

        // Verify database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var task = await context.Tasks.FindAsync(taskId);

        task.Should().NotBeNull();
        task!.Title.Should().Be("Updated Title");
    }

    [Fact]
    public async Task UpdateTask_ShouldReturnError_WhenNotAuthorized()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("taskowner3@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("otheruser2@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Project", "Description", ownerToken);
        var taskId = await CreateTaskAsync(projectId, "Task", "Description", ownerToken);

        var mutation = $@"
            mutation {{
                updateTask(id: {taskId}, input: {{
                    title: ""Unauthorized Update""
                    description: ""Should fail""
                    priority: HIGH
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Unauthorized");
    }

    [Fact]
    public async Task UpdateTask_ShouldReturnError_WhenTaskNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync("tasknotfound@test.com", "Password123!");

        var mutation = @"
            mutation {
                updateTask(id: 999999, input: {
                    title: ""Updated""
                    description: ""Updated""
                    priority: MEDIUM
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

    // Status Update Tests
    [Fact]
    public async Task UpdateTaskStatus_ShouldPersist_WhenValidTransition()
    {
        // Arrange
        var token = await GetAuthTokenAsync("taskstatus2@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Task", "Description", token);

        var mutation = $@"
            mutation {{
                updateTaskStatus(input: {{
                    taskId: {taskId}
                    newStatus: IN_PROGRESS
                }}) {{
                    id
                    status
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        var status = int.Parse(response.GetProperty("data").GetProperty("updateTaskStatus").GetProperty("status").ToString());
        status.Should().Be(1); // InProgress = 1

        // Verify database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var task = await context.Tasks.FindAsync(taskId);

        task.Should().NotBeNull();
        task!.Status.Should().Be((TaskManagement.Domain.ValueObjects.TaskStatus)1);
    }

    [Fact]
    public async Task UpdateTaskStatus_ShouldReturnError_WhenInvalidTransition()
    {
        // Arrange
        var token = await GetAuthTokenAsync("invalidtransition@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Task", "Description", token);

        // First move to Done (Todo -> InProgress -> Done)
        await ExecuteGraphQLAsync($@"
            mutation {{
                updateTaskStatus(input: {{
                    taskId: {taskId}
                    newStatus: IN_PROGRESS
                }}) {{ id }}
            }}", token);

        await ExecuteGraphQLAsync($@"
            mutation {{
                updateTaskStatus(input: {{
                    taskId: {taskId}
                    newStatus: DONE
                }}) {{ id }}
            }}", token);

        // Try to move back to Todo (should fail for non-admin)
        var mutation = $@"
            mutation {{
                updateTaskStatus(input: {{
                    taskId: {taskId}
                    newStatus: TODO
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, token);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("transition");
    }

    // Query Tests
    [Fact]
    public async Task GetTask_ShouldReturnDetails_WhenAuthorized()
    {
        // Arrange
        var token = await GetAuthTokenAsync("gettask@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        var taskId = await CreateTaskAsync(projectId, "Task Title", "Task Description", token);

        var query = $@"
            query {{
                task(id: {taskId}) {{
                    id
                    title
                    description
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(query, token);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("task").GetProperty("title").GetString()
            .Should().Be("Task Title");
    }

    [Fact]
    public async Task GetProjectTasks_ShouldReturnAll_WhenMember()
    {
        // Arrange
        var token = await GetAuthTokenAsync("projecttasks@test.com", "Password123!");
        var projectId = await CreateProjectAsync("Project", "Description", token);
        await CreateTaskAsync(projectId, "Task 1", "Description 1", token);
        await CreateTaskAsync(projectId, "Task 2", "Description 2", token);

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

    [Fact]
    public async Task GetProjectTasks_ShouldReturnError_WhenNotMember()
    {
        // Arrange
        var ownerToken = await GetAuthTokenAsync("projectowner100@test.com", "Password123!");
        var otherToken = await GetAuthTokenAsync("othertaskuser100@test.com", "Password123!");

        var projectId = await CreateProjectAsync("Private Project", "Description", ownerToken);
        await CreateTaskAsync(projectId, "Task", "Description", ownerToken);

        var query = $@"
            query {{
                projectTasks(projectId: {projectId}) {{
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
}
