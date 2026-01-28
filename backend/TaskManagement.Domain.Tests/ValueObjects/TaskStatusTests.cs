using FluentAssertions;
using DomainTaskStatus = TaskManagement.Domain.ValueObjects.TaskStatus;

namespace TaskManagement.Domain.Tests.ValueObjects
{
    public class TaskStatusTests : TestBase
    {
        // Enum Value Tests
        [Fact]
        public void TaskStatus_ShouldHaveToDoValue()
        {
            // Assert
            ((int)DomainTaskStatus.Todo)
                .Should()
                .Be(0);
        }

        [Fact]
        public void TaskStatus_ShouldHaveInProgressValue()
        {
            // Assert
            ((int)DomainTaskStatus.InProgress)
                .Should()
                .Be(1);
        }

        [Fact]
        public void TaskStatus_ShouldHaveDoneValue()
        {
            // Assert
            ((int)DomainTaskStatus.Done)
                .Should()
                .Be(2);
        }

        // String Conversion Tests
        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForTodo()
        {
            // Arrange
            var status = DomainTaskStatus.Todo;

            // Act
            var result = status.ToString();

            // Assert
            result.Should().Be("Todo");
        }

        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForInProgress()
        {
            // Arrange
            var status = DomainTaskStatus.InProgress;

            // Act
            var result = status.ToString();

            // Assert
            result.Should().Be("InProgress");
        }

        [Fact]
        public void ToString_ShouldReturnCorrectValue_ForDone()
        {
            // Arrange
            var status = DomainTaskStatus.Done;

            // Act
            var result = status.ToString();

            // Assert
            result.Should().Be("Done");
        }

        [Theory]
        [InlineData("Todo", DomainTaskStatus.Todo)]
        [InlineData("InProgress", DomainTaskStatus.InProgress)]
        [InlineData("Done", DomainTaskStatus.Done)]
        public void Parse_ShouldReturnCorrectEnum_WhenValidString(
            string input,
            DomainTaskStatus expected
        )
        {
            // Act
            var result = Enum.Parse<DomainTaskStatus>(input);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void TaskStatus_ShouldBeComparable()
        {
            // Arrange
            var todo = DomainTaskStatus.Todo;
            var inProgress = DomainTaskStatus.InProgress;
            var done = DomainTaskStatus.Done;

            // Assert
            (todo < inProgress)
                .Should()
                .BeTrue();
            (inProgress < done).Should().BeTrue();
            (todo < done).Should().BeTrue();
        }
    }
}
