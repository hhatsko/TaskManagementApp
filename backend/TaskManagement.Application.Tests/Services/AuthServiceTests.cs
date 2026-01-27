using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;
using Xunit;
using Task = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Tests.Services;

public class AuthServiceTests : TestBase
{
    private readonly AuthService _authService;
    private readonly Mock<IUserRepository> _mockUserRepository;

    public AuthServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        MockUnitOfWork.Setup(u => u.Users).Returns(_mockUserRepository.Object);
        _authService = new AuthService(MockUnitOfWork.Object);
    }

    [Fact]
    public async Task Login_ShouldReturnUser_WhenCredentialsValid()
    {
        // Arrange
        var email = "test@example.com";
        var password = "Password123!";
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

        var user = User.Create(
            email,
            hashedPassword,
            "Test",
            "User"
        );

        _mockUserRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User> { user });

        var loginDto = new LoginDto(email, password);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        result.Should().NotBeNull();
        result.Email.Value.Should().Be(email);
    }

    [Fact]
    public async Task Login_ShouldReturnNull_WhenCredentialsInvalid()
    {
        // Arrange
        var email = "test@example.com";
        var password = "WrongPassword";

        _mockUserRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        var loginDto = new LoginDto(email, password);

        // Act
        Func<Task> act = async () => await _authService.LoginAsync(loginDto);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid email or password");
    }
}
