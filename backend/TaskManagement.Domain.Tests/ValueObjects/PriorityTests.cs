using FluentAssertions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Tests.ValueObjects
{
    public class PriorityTests : TestBase
    {
        // Enum Value Tests
        [Fact]
        public void Priority_ShouldHaveLowValue()
        {
            // Assert
            ((int)Priority.Low)
                .Should()
                .Be(0);
        }

        [Fact]
        public void Priority_ShouldHaveMediumValue()
        {
            // Assert
            ((int)Priority.Medium)
                .Should()
                .Be(1);
        }

        [Fact]
        public void Priority_ShouldHaveHighValue()
        {
            // Assert
            ((int)Priority.High)
                .Should()
                .Be(2);
        }

        [Fact]
        public void Priority_ShouldHaveCriticalValue()
        {
            // Assert
            ((int)Priority.Critical)
                .Should()
                .Be(3);
        }

        // String Conversion Tests
        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForLow()
        {
            // Arrange
            var priority = Priority.Low;

            // Act
            var result = priority.ToString();

            // Assert
            result.Should().Be("Low");
        }

        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForMedium()
        {
            // Arrange
            var priority = Priority.Medium;

            // Act
            var result = priority.ToString();

            // Assert
            result.Should().Be("Medium");
        }

        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForHigh()
        {
            // Arrange
            var priority = Priority.High;

            // Act
            var result = priority.ToString();

            // Assert
            result.Should().Be("High");
        }

        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForCritical()
        {
            // Arrange
            var priority = Priority.Critical;

            // Act
            var result = priority.ToString();

            // Assert
            result.Should().Be("Critical");
        }

        [Theory]
        [InlineData("Low", Priority.Low)]
        [InlineData("Medium", Priority.Medium)]
        [InlineData("High", Priority.High)]
        [InlineData("Critical", Priority.Critical)]
        public void Parse_ShouldReturnCorrectEnum_WhenValidString(string input, Priority expected)
        {
            // Act
            var result = Enum.Parse<Priority>(input);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void Priority_ShouldBeComparable()
        {
            // Arrange
            var low = Priority.Low;
            var medium = Priority.Medium;
            var high = Priority.High;
            var critical = Priority.Critical;

            // Assert
            (low < medium)
                .Should()
                .BeTrue();
            (medium < high).Should().BeTrue();
            (high < critical).Should().BeTrue();
            (low < critical).Should().BeTrue();
        }
    }
}
