using FluentAssertions;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Entities
{
    public class UserTests : TestBase
    {
        // Factory Method Tests
        [Fact]
        public void Create_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var email = "test@example.com";
            var passwordHash = "hashedpassword123";
            var firstName = "John";
            var lastName = "Doe";

            // Act
            var user = User.Create(email, passwordHash, firstName, lastName);

            // Assert
            user.Should().NotBeNull();
            user.Email.Value.Should().Be(email);
            user.PasswordHash.Should().Be(passwordHash);
            user.FirstName.Should().Be(firstName);
            user.LastName.Should().Be(lastName);
            user.Role.Should().Be(Roles.User);
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Create_ShouldSucceed_WhenAdminRole()
        {
            // Arrange
            var email = "admin@example.com";
            var passwordHash = "hashedpassword";
            var firstName = "Admin";
            var lastName = "User";

            // Act
            var user = User.Create(email, passwordHash, firstName, lastName, Roles.Admin);

            // Assert
            user.Role.Should().Be(Roles.Admin);
        }

        [Fact]
        public void Create_ShouldThrowException_WhenFirstNameEmpty()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "password", "", "Doe");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*First name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenFirstNameNull()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "password", null!, "Doe");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*First name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenFirstNameTooLong()
        {
            // Arrange
            var email = "test@example.com";
            var longName = new string('a', 101);

            // Act
            var act = () => User.Create(email, "password", longName, "Doe");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*First name*exceed*100*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenLastNameEmpty()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "password", "John", "");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Last name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenLastNameNull()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "password", "John", null!);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Last name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenLastNameTooLong()
        {
            // Arrange
            var email = "test@example.com";
            var longName = new string('a', 101);

            // Act
            var act = () => User.Create(email, "password", "John", longName);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Last name*exceed*100*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenPasswordHashEmpty()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "", "John", "Doe");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Password hash*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenPasswordHashNull()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, null!, "John", "Doe");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Password hash*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenEmailInvalid()
        {
            // Act
            var act = () => User.Create("invalid-email", "password", "John", "Doe");

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void Create_ShouldThrowException_WhenRoleInvalid()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var act = () => User.Create(email, "password", "John", "Doe", "InvalidRole");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Invalid role*");
        }

        [Fact]
        public void Create_ShouldTrimWhitespace_WhenNamesHaveSpaces()
        {
            // Arrange
            var email = "test@example.com";

            // Act
            var user = User.Create(email, "password", "  John  ", "  Doe  ");

            // Assert
            user.FirstName.Should().Be("John");
            user.LastName.Should().Be("Doe");
        }

        // Business Logic Tests
        [Fact]
        public void UpdateDetails_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var user = User.Create("old@example.com", "password", "Old", "Name");
            var oldUpdatedAt = user.UpdatedAt;
            Thread.Sleep(10);

            // Act
            user.UpdateDetails("New", "Name", "new@example.com");

            // Assert
            user.FirstName.Should().Be("New");
            user.LastName.Should().Be("Name");
            user.Email.Value.Should().Be("new@example.com");
            user.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenFirstNameEmpty()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Act
            var act = () => user.UpdateDetails("", "Doe", "test@example.com");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*First name*required*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenLastNameEmpty()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Act
            var act = () => user.UpdateDetails("John", "", "test@example.com");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Last name*required*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenEmailInvalid()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Act
            var act = () => user.UpdateDetails("John", "Doe", "invalid-email");

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void UpdatePassword_ShouldSucceed_WhenValidPassword()
        {
            // Arrange
            var user = User.Create("test@example.com", "oldpassword", "John", "Doe");
            var oldPasswordHash = user.PasswordHash;
            var oldUpdatedAt = user.UpdatedAt;
            Thread.Sleep(10);

            // Act
            user.UpdatePassword("newpassword123");

            // Assert
            user.PasswordHash.Should().Be("newpassword123");
            user.PasswordHash.Should().NotBe(oldPasswordHash);
            user.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void UpdatePassword_ShouldThrowException_WhenPasswordEmpty()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Act
            var act = () => user.UpdatePassword("");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Password hash*required*");
        }

        [Fact]
        public void UpdatePassword_ShouldThrowException_WhenPasswordNull()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Act
            var act = () => user.UpdatePassword(null!);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Password hash*required*");
        }

        // State Tests
        [Fact]
        public void CreatedAt_ShouldBeSet_WhenUserCreated()
        {
            // Act
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Assert
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdatedAt_ShouldBeSet_WhenUserCreated()
        {
            // Act
            var user = User.Create("test@example.com", "password", "John", "Doe");

            // Assert
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdatedAt_ShouldChange_WhenProfileUpdated()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");
            var oldUpdatedAt = user.UpdatedAt;
            Thread.Sleep(10);

            // Act
            user.UpdateDetails("Jane", "Smith", "jane@example.com");

            // Assert
            user.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void UpdatedAt_ShouldChange_WhenPasswordUpdated()
        {
            // Arrange
            var user = User.Create("test@example.com", "password", "John", "Doe");
            var oldUpdatedAt = user.UpdatedAt;
            Thread.Sleep(10);

            // Act
            user.UpdatePassword("newpassword");

            // Assert
            user.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }
    }
}
