using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.API;
using TaskManagement.Infrastructure.Models;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

[Collection("Integration Tests")]
public class UserMutationTests : TestBase
{
    public UserMutationTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    // Registration Tests
    [Fact]
    public async Task Register_ShouldCreateUser_WhenValidData()
    {
        // Arrange
        var email = UniqueEmail("newuser");
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""Password123!""
                    firstName: ""John""
                    lastName: ""Doe""
                }}) {{
                    user {{
                        email
                        firstName
                        lastName
                    }}
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        if (response.TryGetProperty("errors", out var errors))
        {
            throw new Exception($"GraphQL errors: {errors}");
        }
        response.GetProperty("data").GetProperty("register").GetProperty("user").GetProperty("email").GetString()
            .Should().Be(email);
        response.GetProperty("data").GetProperty("register").GetProperty("user").GetProperty("firstName").GetString()
            .Should().Be("John");
        response.GetProperty("data").GetProperty("register").GetProperty("token").GetString()
            .Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_ShouldReturnToken_WhenSuccessful()
    {
        // Arrange
        var email = UniqueEmail("tokentest");
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""Password123!""
                    firstName: ""Token""
                    lastName: ""Test""
                }}) {{
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        var token = response.GetProperty("data").GetProperty("register").GetProperty("token").GetString();
        token.Should().NotBeNullOrEmpty();
        token.Should().Contain(".");  // JWT tokens contain dots
    }

    [Fact]
    public async Task Register_ShouldPersistUser_ToDatabase()
    {
        // Arrange
        var email = UniqueEmail("persist");
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""Password123!""
                    firstName: ""Persist""
                    lastName: ""Test""
                }}) {{
                    user {{
                        id
                        email
                    }}
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);
        var userId = int.Parse(response.GetProperty("data").GetProperty("register").GetProperty("user").GetProperty("id").ToString());

        // Assert - Query database directly
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
        var user = await context.Users.FindAsync(userId);

        user.Should().NotBeNull();
        user!.Email.Value.Should().Be(email);
        user.FirstName.Should().Be("Persist");
        user.LastName.Should().Be("Test");
    }

    [Fact]
    public async Task Register_ShouldHashPassword_BeforeStoring()
    {
        // Arrange
        var email = UniqueEmail("hashtest");
        var password = "PlainPassword123!";
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""{password}""
                    firstName: ""Hash""
                    lastName: ""Test""
                }}) {{
                    user {{
                        id
                    }}
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);
        var userId = int.Parse(response.GetProperty("data").GetProperty("register").GetProperty("user").GetProperty("id").ToString());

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
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""Password123!""
                    firstName: ""First""
                    lastName: ""User""
                }}) {{
                    token
                }}
            }}";

        // First registration
        await ExecuteGraphQLAsync(mutation);

        // Act - Try to register again with same email
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMessage = errors[0].GetProperty("message").GetString();

        // If we get "Unexpected Execution Error", check extensions for actual error
        if (errorMessage == "Unexpected Execution Error" &&
            errors[0].TryGetProperty("extensions", out var extensions) &&
            extensions.TryGetProperty("message", out var actualMessage))
        {
            actualMessage.GetString().Should().Match(msg => msg.Contains("email") || msg.Contains("exists") || msg.Contains("already"));
        }
        else
        {
            errorMessage.Should().Match(msg => msg.Contains("email") || msg.Contains("exists") || msg.Contains("already") || msg.Contains("Error"));
        }
    }

    [Fact]
    public async Task Register_ShouldReturnError_WhenValidationFails()
    {
        // Arrange - Invalid email format
        var mutation = @"
            mutation {
                register(input: {
                    email: ""invalid-email""
                    password: ""Password123!""
                    firstName: ""Test""
                    lastName: ""User""
                }) {
                    token
                }
            }";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeTrue();
    }

    [Fact]
    public async Task Register_ShouldReturnError_WhenPasswordTooShort()
    {
        // Arrange
        var email = UniqueEmail("shortpass");
        var mutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""123""
                    firstName: ""Test""
                    lastName: ""User""
                }}) {{
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors[0].GetProperty("message").GetString()
            .Should().Contain("Password");
    }

    // Login Tests
    [Fact]
    public async Task Login_ShouldReturnToken_WhenCredentialsValid()
    {
        // Arrange - First register a user
        var email = UniqueEmail("logintest");
        var password = "Password123!";
        await GetAuthTokenAsync(email, password); // This registers the user

        var mutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""{password}""
                }}) {{
                    token
                    user {{
                        email
                    }}
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("login").GetProperty("token").GetString()
            .Should().NotBeNullOrEmpty();
        response.GetProperty("data").GetProperty("login").GetProperty("user").GetProperty("email").GetString()
            .Should().Be(email);
    }

    [Fact]
    public async Task Login_ShouldReturnError_WhenCredentialsInvalid()
    {
        // Arrange - Register user first
        var email = UniqueEmail("wrongpassword");
        await GetAuthTokenAsync(email, "CorrectPassword123!");

        var mutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""WrongPassword123!""
                }}) {{
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Invalid") || msg.Contains("password") || msg.Contains("Error"));
    }

    [Fact]
    public async Task Login_ShouldReturnError_WhenUserNotFound()
    {
        // Arrange
        var email = UniqueEmail("nonexistent");
        var mutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""Password123!""
                }}) {{
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(mutation);

        // Assert
        response.TryGetProperty("errors", out var errors).Should().BeTrue();
        var errorMsg = errors[0].GetProperty("message").GetString();
        errorMsg.Should().Match(msg => msg.Contains("Invalid") || msg.Contains("not found") || msg.Contains("Error"));
    }

    [Fact]
    public async Task Login_ShouldVerifyPassword_FromDatabase()
    {
        // Arrange - Register user
        var email = UniqueEmail("verifypass");
        var password = "CorrectPassword123!";
        var registerMutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""{password}""
                    firstName: ""Verify""
                    lastName: ""Pass""
                }}) {{
                    user {{
                        id
                    }}
                }}
            }}";

        await ExecuteGraphQLAsync(registerMutation);

        // Login with correct password
        var loginMutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""{password}""
                }}) {{
                    token
                }}
            }}";

        // Act
        var response = await ExecuteGraphQLAsync(loginMutation);

        // Assert
        response.TryGetProperty("errors", out _).Should().BeFalse();
        response.GetProperty("data").GetProperty("login").GetProperty("token").GetString()
            .Should().NotBeNullOrEmpty();
    }
}
