using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementClientNS;

namespace TaskManagement.Integration.Tests.GraphQL
{
    [Collection("Integration Tests")]
    public class QueryTests : TestBase
    {
        private readonly ITaskManagementClient _client;

        public QueryTests(CustomWebApplicationFactory factory)
            : base(factory)
        {
            _client = factory.Services.GetRequiredService<ITaskManagementClient>();
        }

        // Project Queries
        [Fact]
        public async Task GetProjects_ShouldReturnUserProjects_WhenAuthenticated()
        {
            // Arrange
            var email = UniqueEmail("queryprojects");
            var token = await GetAuthTokenAsync(email, "Password123!");
            await CreateProjectAsync(
                UniqueName("Query Project 1"),
                UniqueDescription("Description 1"),
                token
            );
            await CreateProjectAsync(
                UniqueName("Query Project 2"),
                UniqueDescription("Description 2"),
                token
            );

            var httpClient = CreateAuthHttpClient(token);
            // Act
            var result = await _client.GetProjects.WithHttpClient(httpClient).ExecuteAsync();

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var projects = result.Data?.Projects;
            projects.Should().NotBeNull();
            projects!.Count.Should().BeGreaterOrEqualTo(2);
        }

        [Fact]
        public async Task GetProjects_ShouldReturnEmpty_WhenNoProjects()
        {
            // Arrange
            var email = UniqueEmail("noprojects");
            var token = await GetAuthTokenAsync(email, "Password123!");

            var httpClient = CreateAuthHttpClient(token);
            // Act
            var result = await _client.GetProjects.WithHttpClient(httpClient).ExecuteAsync();

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var projects = result.Data?.Projects;
            projects.Should().NotBeNull();
            projects!.Count.Should().Be(0);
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

            var httpClient = CreateAuthHttpClient(token);
            // Act
            var result = await _client
                .GetProject.WithHttpClient(httpClient)
                .ExecuteAsync(projectId);

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var project = result.Data?.Project;
            project.Should().NotBeNull();
            project!.Name.Should().Be(projectName);
            project.Description.Should().Be(projectDesc);
        }

        [Fact]
        public async Task GetProject_ShouldReturnError_WhenNotMember()
        {
            // Arrange
            var ownerEmail = UniqueEmail("queryowner");
            var otherEmail = UniqueEmail("queryother");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Private Query Project"),
                UniqueDescription("Description"),
                ownerToken
            );

            var httpClient = CreateAuthHttpClient(otherToken);
            // Act
            var result = await _client
                .GetProject.WithHttpClient(httpClient)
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

        // Task Queries
        [Fact]
        public async Task GetTask_ShouldReturnDetails_WhenAuthorized()
        {
            // Arrange
            var email = UniqueEmail("querytask");
            var taskTitle = UniqueName("Query Task Title");
            var taskDesc = UniqueDescription("Query Task Description");
            var token = await GetAuthTokenAsync(email, "Password123!");
            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                token
            );
            var taskId = await CreateTaskAsync(projectId, taskTitle, taskDesc, token);

            var httpClient = CreateAuthHttpClient(token);
            // Act
            var result = await _client.GetTask.WithHttpClient(httpClient).ExecuteAsync(taskId);

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var task = result.Data?.Task;
            task.Should().NotBeNull();
            task!.Title.Should().Be(taskTitle);
            task.Description.Should().Be(taskDesc);
        }

        [Fact]
        public async Task GetTask_ShouldReturnError_WhenNotAuthorized()
        {
            // Arrange
            var ownerEmail = UniqueEmail("taskqueryowner");
            var otherEmail = UniqueEmail("taskqueryother");
            var ownerToken = await GetAuthTokenAsync(ownerEmail, "Password123!");
            var otherToken = await GetAuthTokenAsync(otherEmail, "Password123!");

            var projectId = await CreateProjectAsync(
                UniqueName("Project"),
                UniqueDescription("Description"),
                ownerToken
            );
            var taskId = await CreateTaskAsync(
                projectId,
                UniqueName("Private Task"),
                UniqueDescription("Description"),
                ownerToken
            );

            var httpClient = CreateAuthHttpClient(otherToken);
            // Act
            var result = await _client.GetTask.WithHttpClient(httpClient).ExecuteAsync(taskId);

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

        // User Queries
        [Fact]
        public async Task GetCurrentUser_ShouldReturnProfile_WhenAuthenticated()
        {
            // Arrange
            var email = UniqueEmail("currentuser");
            var token = await GetAuthTokenAsync(email, "Password123!");

            var httpClient = CreateAuthHttpClient(token);
            // Act
            var result = await _client.GetCurrentUser.WithHttpClient(httpClient).ExecuteAsync();

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var user = result.Data?.Me;
            user.Should().NotBeNull();
            user!.Email.Value.Should().Be(email);
        }

        [Fact]
        public async Task GetCurrentUser_ShouldReturnError_WhenNotAuthenticated()
        {
            // Arrange
            // Act - No token
            var result = await _client.GetCurrentUser.ExecuteAsync();

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result.Errors![0].Message.Should().Contain("authorized");
        }
    }
}
