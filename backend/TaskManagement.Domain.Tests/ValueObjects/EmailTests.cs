using FluentAssertions;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;
using Xunit;

namespace TaskManagement.Domain.Tests.ValueObjects;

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
}
