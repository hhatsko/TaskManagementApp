using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Infrastructure.Models;
using TaskManagementClientNS;

namespace TaskManagement.Integration.Tests.GraphQL
{
    [Collection("Integration Tests")]
    public class UserMutationTests : TestBase
    {
        private readonly ITaskManagementClient _client;

        public UserMutationTests(CustomWebApplicationFactory factory)
            : base(factory)
        {
            _client = factory.Services.GetRequiredService<ITaskManagementClient>();
        }

        // Registration Tests
        [Fact]
        public async Task Register_ShouldCreateUser_WhenValidData()
        {
            // Arrange
            var email = UniqueEmail("newuser");
            var password = "Password123!";
            var firstName = "John";
            var lastName = "Doe";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var user = result.Data?.Register?.User;
            user.Should().NotBeNull();
            user!.Email.Value.Should().Be(email);
            user.FirstName.Should().Be(firstName);
            user.LastName.Should().Be(lastName);
            result.Data?.Register?.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Register_ShouldReturnToken_WhenSuccessful()
        {
            // Arrange
            var email = UniqueEmail("tokentest");
            var password = "Password123!";
            var firstName = "Token";
            var lastName = "Test";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            var token = result.Data?.Register?.Token;
            token.Should().NotBeNullOrEmpty();
            token.Should().Contain("."); // JWT tokens contain dots
        }

        [Fact]
        public async Task Register_ShouldPersistUser_ToDatabase()
        {
            // Arrange
            var email = UniqueEmail("persist");
            var password = "Password123!";
            var firstName = "Persist";
            var lastName = "Test";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );
            result.Errors.Should().BeNullOrEmpty();
            var userId = result.Data?.Register?.User?.Id;
            userId.Should().NotBeNull();

            // Assert - Query database directly
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var user = await context.Users.FindAsync(userId);

            user.Should().NotBeNull();
            user!.Email.Value.Should().Be(email);
            user.FirstName.Should().Be(firstName);
            user.LastName.Should().Be(lastName);
        }

        [Fact]
        public async Task Register_ShouldHashPassword_BeforeStoring()
        {
            // Arrange
            var email = UniqueEmail("hashtest");
            var password = "PlainPassword123!";
            var firstName = "Hash";
            var lastName = "Test";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );
            result.Errors.Should().BeNullOrEmpty();
            var userId = result.Data?.Register?.User?.Id;
            userId.Should().NotBeNull();

            // Assert - Verify password is hashed
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            var user = await context.Users.FindAsync(userId);
            user.Should().NotBeNull();
            user!.PasswordHash.Should().NotBe(password);
            user.PasswordHash.Should().StartWith("$2"); // BCrypt hash prefix
        }

        [Fact]
        public async Task Register_ShouldReturnError_WhenEmailExists()
        {
            // Arrange
            var email = UniqueEmail("duplicate");
            var password = "Password123!";
            var firstName = "First";
            var lastName = "User";

            // First registration
            var firstResult = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );
            firstResult.Errors.Should().BeNullOrEmpty();

            // Act - Try to register again with same email
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            var errorMessage = result.Errors![0].Message;
            errorMessage
                .Should()
                .Match(msg =>
                    msg.Contains("email")
                    || msg.Contains("exists")
                    || msg.Contains("already")
                    || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task Register_ShouldReturnError_WhenValidationFails()
        {
            // Arrange - Invalid email format
            var email = "invalid-email";
            var password = "Password123!";
            var firstName = "Test";
            var lastName = "User";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Register_ShouldReturnError_WhenPasswordTooShort()
        {
            // Arrange
            var email = UniqueEmail("shortpass");
            var password = "123";
            var firstName = "Test";
            var lastName = "User";

            // Act
            var result = await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result.Errors![0].Message.Should().Contain("Password");
        }

        // Login Tests
        [Fact]
        public async Task Login_ShouldReturnToken_WhenCredentialsValid()
        {
            // Arrange - First register a user
            var email = UniqueEmail("logintest");
            var password = "Password123!";
            var firstName = "Login";
            var lastName = "Test";
            await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Act
            var result = await _client.Login.ExecuteAsync(
                new LoginInput { Email = email, Password = password }
            );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            result.Data?.Login?.Token.Should().NotBeNullOrEmpty();
            result.Data?.Login?.User?.Email.Value.Should().Be(email);
        }

        [Fact]
        public async Task Login_ShouldReturnError_WhenCredentialsInvalid()
        {
            // Arrange - Register user first
            var email = UniqueEmail("wrongpassword");
            var password = "CorrectPassword123!";
            var firstName = "Wrong";
            var lastName = "Password";
            await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Act
            var result = await _client.Login.ExecuteAsync(
                new LoginInput { Email = email, Password = "WrongPassword123!" }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result
                .Errors![0]
                .Message.Should()
                .Match(msg =>
                    msg.Contains("Invalid") || msg.Contains("password") || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task Login_ShouldReturnError_WhenUserNotFound()
        {
            // Arrange
            var email = UniqueEmail("nonexistent");
            var password = "Password123!";

            // Act
            var result = await _client.Login.ExecuteAsync(
                new LoginInput { Email = email, Password = password }
            );

            // Assert
            result.Errors.Should().NotBeNullOrEmpty();
            result
                .Errors![0]
                .Message.Should()
                .Match(msg =>
                    msg.Contains("Invalid") || msg.Contains("not found") || msg.Contains("Error")
                );
        }

        [Fact]
        public async Task Login_ShouldVerifyPassword_FromDatabase()
        {
            // Arrange - Register user
            var email = UniqueEmail("verifypass");
            var password = "CorrectPassword123!";
            var firstName = "Verify";
            var lastName = "Pass";
            await _client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                }
            );

            // Act
            var result = await _client.Login.ExecuteAsync(
                new LoginInput { Email = email, Password = password }
            );

            // Assert
            result.Errors.Should().BeNullOrEmpty();
            result.Data?.Login?.Token.Should().NotBeNullOrEmpty();
        }
    }
}
