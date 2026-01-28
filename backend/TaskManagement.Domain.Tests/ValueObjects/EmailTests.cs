using FluentAssertions;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Tests.ValueObjects
{
    public class EmailTests : TestBase
    {
        [Fact]
        public void Email_ShouldCreate_WhenValid()
        {
            // Arrange
            var validEmail = "test@example.com";

            // Act
            var email = Email.Create(validEmail);

            // Assert
            email.Value.Should().Be(validEmail);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid")]
        [InlineData("@example.com")]
        [InlineData("test@")]
        public void Email_ShouldThrowException_WhenInvalid(string invalidEmail)
        {
            // Act
            Action act = () => Email.Create(invalidEmail);

            // Assert
            act.Should().Throw<DomainException>();
        }

        // Additional Edge Cases
        [Fact]
        public void Email_ShouldThrowException_WhenContainsSpaces()
        {
            // Act
            var act = () => Email.Create("test user@example.com");

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void Email_ShouldThrowException_WhenMultipleAtSymbols()
        {
            // Act
            var act = () => Email.Create("test@@example.com");

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void Email_ShouldThrowException_WhenTooLong()
        {
            // Arrange
            var longEmail = new string('a', 250) + "@example.com";

            // Act
            var act = () => Email.Create(longEmail);

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void Email_ShouldThrowException_WhenNull()
        {
            // Act
            var act = () => Email.Create(null!);

            // Assert
            act.Should().Throw<DomainException>();
        }

        // Equality Tests
        [Fact]
        public void Email_ShouldBeEqual_WhenSameValue()
        {
            // Arrange
            var email1 = Email.Create("test@example.com");
            var email2 = Email.Create("test@example.com");

            // Assert
            email1.Should().Be(email2);
        }

        [Fact]
        public void Email_ShouldNotBeEqual_WhenDifferentValue()
        {
            // Arrange
            var email1 = Email.Create("test1@example.com");
            var email2 = Email.Create("test2@example.com");

            // Assert
            email1.Should().NotBe(email2);
        }

        [Fact]
        public void Email_GetHashCode_ShouldBeSame_WhenSameValue()
        {
            // Arrange
            var email1 = Email.Create("test@example.com");
            var email2 = Email.Create("test@example.com");

            // Assert
            email1.GetHashCode().Should().Be(email2.GetHashCode());
        }

        // ToString Tests
        [Fact]
        public void ToString_ShouldReturnEmailValue()
        {
            // Arrange
            var emailValue = "test@example.com";
            var email = Email.Create(emailValue);

            // Act
            var result = email.ToString();

            // Assert
            result.Should().Be(emailValue);
        }

        // Valid Email Formats
        [Theory]
        [InlineData("simple@example.com")]
        [InlineData("user.name@example.com")]
        [InlineData("user+tag@example.co.uk")]
        [InlineData("user_name@example.org")]
        [InlineData("123@example.com")]
        public void Email_ShouldCreate_WhenValidFormats(string validEmail)
        {
            // Act
            var email = Email.Create(validEmail);

            // Assert
            email.Value.Should().Be(validEmail);
        }
    }
}
