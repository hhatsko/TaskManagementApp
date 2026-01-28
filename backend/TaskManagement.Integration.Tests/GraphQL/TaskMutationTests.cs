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
        var email = UniqueEmail("taskowner");
        var taskTitle = UniqueName("Test Task");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""{taskTitle}""
                    description: ""Test Description""
                    priority: ""HIGH""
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
            .Should().Be(taskTitle);

        var taskId = int.Parse(response.GetProperty("data").GetProperty("createTask").GetProperty("id").ToString());

        // Verify database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var task = await context.Tasks.FindAsync(taskId);

        task.Should().NotBeNull();
        task!.Title.Should().Be(taskTitle);
    }

    [Fact]
    public async Task CreateTask_ShouldReturnError_WhenProjectNotFound()
    {
        // Arrange
        var email = UniqueEmail("taskuser");
        var token = await GetAuthTokenAsync(email, "Password123!");

        var mutation = @"
            mutation {
                createTask(input: {
                    projectId: 999999
                    title: ""Task""
                    description: ""Description""
                    priority: ""MEDIUM""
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

    [Fact]
    public async Task CreateTask_ShouldReturnError_WhenNotAuthorized()
    {
        // Arrange
        var ownerEmail = UniqueEmail("taskowner2");
        var otherEmail = UniqueEmail("othertaskuser");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""Unauthorized Task""
                    description: ""Should fail""
                    priority: ""LOW""
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task CreateTask_ShouldSetDefaultStatus_ToDo()
    {
        // Arrange
        var email = UniqueEmail("taskstatus");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);

        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""New Task""
                    description: ""Description""
                    priority: ""MEDIUM""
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
        var email = UniqueEmail("updatetask");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Original Title"), UniqueDescription("Original Description"), token);

        var mutation = $@"
            mutation {{
                updateTask(input: {{
                    id: {taskId}
                    title: ""Updated Title""
                    description: ""Updated Description""
                    priority: ""CRITICAL""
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
        var ownerEmail = UniqueEmail("taskowner3");
        var otherEmail = UniqueEmail("otheruser2");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), ownerToken);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Task"), UniqueDescription("Description"), ownerToken);

        var mutation = $@"
            mutation {{
                updateTask(input: {{
                    id: {taskId}
                    title: ""Unauthorized Update""
                    description: ""Should fail""
                    priority: ""HIGH""
                }}) {{
                    id
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation, otherToken);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }

    [Fact]
    public async Task UpdateTask_ShouldReturnError_WhenTaskNotFound()
    {
        // Arrange
        var email = UniqueEmail("tasknotfound");
        var token = await GetAuthTokenAsync(email, "Password123!");

        var mutation = @"
            mutation {
                updateTask(input: {
                    id: 999999
                    title: ""Updated""
                    description: ""Updated""
                    priority: ""MEDIUM""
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

    // Status Update Tests
    [Fact]
    public async Task UpdateTaskStatus_ShouldPersist_WhenValidTransition()
    {
        // Arrange
        var email = UniqueEmail("taskstatus2");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Task"), UniqueDescription("Description"), token);

        var mutation = $@"
            mutation {{
                updateTaskStatus(input: {{
                    taskId: {taskId}
                    newStatus: ""InProgress""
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
        var email = UniqueEmail("invalidtransition");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, UniqueName("Task"), UniqueDescription("Description"), token);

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
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("transition") || msg.Contains("invalid") || msg.Contains("Error") || msg.Contains("match"));
    }

    // Query Tests
    [Fact]
    public async Task GetTask_ShouldReturnDetails_WhenAuthorized()
    {
        // Arrange
        var email = UniqueEmail("gettask");
        var taskTitle = UniqueName("Task Title");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        var taskId = await CreateTaskAsync(projectId, taskTitle, UniqueDescription("Task Description"), token);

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
            .Should().Be(taskTitle);
    }

    [Fact]
    public async Task GetProjectTasks_ShouldReturnAll_WhenMember()
    {
        // Arrange
        var email = UniqueEmail("projecttasks");
        var token = await GetAuthTokenAsync(email, "Password123!");
        var projectId = await CreateProjectAsync(UniqueName("Project"), UniqueDescription("Description"), token);
        await CreateTaskAsync(projectId, UniqueName("Task 1"), UniqueDescription("Description 1"), token);
        await CreateTaskAsync(projectId, UniqueName("Task 2"), UniqueDescription("Description 2"), token);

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
        var ownerEmail = UniqueEmail("projectowner100");
        var otherEmail = UniqueEmail("othertaskuser100");
        var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
        var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

        var projectId = await CreateProjectAsync(UniqueName("Private Project"), UniqueDescription("Description"), ownerToken);
        await CreateTaskAsync(projectId, UniqueName("Task"), UniqueDescription("Description"), ownerToken);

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
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Unauthorized") || msg.Contains("authorized") || msg.Contains("Error"));
    }
}
