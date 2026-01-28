using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using Task = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Tests.Services
{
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

            var user = User.Create(email, hashedPassword, "Test", "User");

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
            await act.Should()
                .ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Invalid email or password");
        }

        [Fact]
        public async Task Login_ShouldThrowException_WhenUserNotFound()
        {
            // Arrange
            var loginDto = new LoginDto("nonexistent@example.com", "password");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            // Act
            Func<Task> act = async () => await _authService.LoginAsync(loginDto);

            // Assert
            await act.Should()
                .ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Invalid email or password");
        }

        [Fact]
        public async Task Login_ShouldThrowException_WhenPasswordIncorrect()
        {
            // Arrange
            var email = "test@example.com";
            var correctPassword = "CorrectPassword123!";
            var wrongPassword = "WrongPassword";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(correctPassword);

            var user = User.Create(email, hashedPassword, "Test", "User");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { user });

            var loginDto = new LoginDto(email, wrongPassword);

            // Act
            Func<Task> act = async () => await _authService.LoginAsync(loginDto);

            // Assert
            await act.Should()
                .ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("Invalid email or password");
        }

        [Fact]
        public async Task Login_ShouldVerifyPasswordHash_WhenLoggingIn()
        {
            // Arrange
            var email = "test@example.com";
            var password = "SecurePassword123!";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = User.Create(email, hashedPassword, "Test", "User");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { user });

            var loginDto = new LoginDto(email, password);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            BCrypt.Net.BCrypt.Verify(password, result.PasswordHash).Should().BeTrue();
        }

        // Registration Tests
        [Fact]
        public async Task Register_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var registerDto = new RegisterDto("newuser@example.com", "password123", "John", "Doe");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            // Act
            var result = await _authService.RegisterAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.Email.Value.Should().Be(registerDto.Email);
            result.FirstName.Should().Be(registerDto.FirstName);
            result.LastName.Should().Be(registerDto.LastName);

            _mockUserRepository.Verify(
                r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task Register_ShouldHashPassword_WhenCreatingUser()
        {
            // Arrange
            var plainPassword = "plainpassword123";
            var registerDto = new RegisterDto("test@example.com", plainPassword, "Test", "User");

            User? capturedUser = null;
            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            _mockUserRepository
                .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
                .Callback<User, CancellationToken>((u, ct) => capturedUser = u);

            // Act
            await _authService.RegisterAsync(registerDto);

            // Assert
            capturedUser.Should().NotBeNull();
            capturedUser!.PasswordHash.Should().NotBe(plainPassword);
            capturedUser.PasswordHash.Should().NotBeNullOrEmpty();
            BCrypt.Net.BCrypt.Verify(plainPassword, capturedUser.PasswordHash).Should().BeTrue();
        }

        [Fact]
        public async Task Register_ShouldThrowException_WhenEmailAlreadyExists()
        {
            // Arrange
            var existingEmail = "existing@example.com";
            var existingUser = User.Create(existingEmail, "hashedPassword", "Existing", "User");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { existingUser });

            var registerDto = new RegisterDto(existingEmail, "password123", "New", "User");

            // Act
            Func<Task> act = async () => await _authService.RegisterAsync(registerDto);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("*already exists*");

            _mockUserRepository.Verify(
                r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
                Times.Never
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task Register_ShouldSaveUser_WhenSuccessful()
        {
            // Arrange
            var registerDto = new RegisterDto("newuser@example.com", "password123", "John", "Doe");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            // Act
            await _authService.RegisterAsync(registerDto);

            // Assert
            _mockUserRepository.Verify(
                r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task Register_ShouldCreateUserWithDefaultRole_WhenNoRoleSpecified()
        {
            // Arrange
            var registerDto = new RegisterDto("user@example.com", "password123", "Regular", "User");

            User? capturedUser = null;
            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User>());

            _mockUserRepository
                .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
                .Callback<User, CancellationToken>((u, ct) => capturedUser = u);

            // Act
            await _authService.RegisterAsync(registerDto);

            // Assert
            capturedUser.Should().NotBeNull();
            capturedUser!.Role.Should().Be("User");
        }

        [Fact]
        public async Task Login_ShouldBeCaseInsensitive_ForEmail()
        {
            // Arrange
            var email = "Test@Example.COM";
            var password = "Password123!";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = User.Create("test@example.com", hashedPassword, "Test", "User");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { user });

            var loginDto = new LoginDto(email, password);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task Register_ShouldBeCaseInsensitive_ForDuplicateEmail()
        {
            // Arrange
            var existingEmail = "test@example.com";
            var newEmail = "TEST@EXAMPLE.COM";
            var existingUser = User.Create(existingEmail, "hash", "Test", "User");

            _mockUserRepository
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<User> { existingUser });

            var registerDto = new RegisterDto(newEmail, "password", "New", "User");

            // Act
            Func<Task> act = async () => await _authService.RegisterAsync(registerDto);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("*already exists*");
        }
    }
}
