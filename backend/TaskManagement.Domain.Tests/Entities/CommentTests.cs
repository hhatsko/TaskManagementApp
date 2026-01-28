using FluentAssertions;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Entities
{
    public class CommentTests : TestBase
    {
        // Factory Method Tests
        [Fact]
        public void Create_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var taskId = 1;
            var userId = 2;
            var content = "This is a test comment";

            // Act
            var comment = Comment.Create(taskId, userId, content);

            // Assert
            comment.Should().NotBeNull();
            comment.TaskId.Should().Be(taskId);
            comment.UserId.Should().Be(userId);
            comment.Content.Should().Be(content);
            comment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Create_ShouldThrowException_WhenContentEmpty()
        {
            // Act
            var act = () => Comment.Create(1, 2, "");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Comment content*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenContentNull()
        {
            // Act
            var act = () => Comment.Create(1, 2, null!);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Comment content*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenContentTooLong()
        {
            // Arrange
            var longContent = new string('a', 2001);

            // Act
            var act = () => Comment.Create(1, 2, longContent);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Comment content*exceed*2000*");
        }

        [Fact]
        public void Create_ShouldTrimWhitespace_WhenContentHasSpaces()
        {
            // Act
            var comment = Comment.Create(1, 2, "  Test Comment  ");

            // Assert
            comment.Content.Should().Be("Test Comment");
        }

        // Business Logic Tests
        [Fact]
        public void EnsureCanBeDeletedBy_ShouldSucceed_WhenUserIsAuthor()
        {
            // Arrange
            var comment = Comment.Create(1, 2, "Test Comment");

            // Act
            var act = () => comment.EnsureCanBeDeletedBy(2, Roles.User);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureCanBeDeletedBy_ShouldSucceed_WhenUserIsAdmin()
        {
            // Arrange
            var comment = Comment.Create(1, 2, "Test Comment");

            // Act
            var act = () => comment.EnsureCanBeDeletedBy(999, Roles.Admin);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureCanBeDeletedBy_ShouldThrowException_WhenUserIsNotAuthorOrAdmin()
        {
            // Arrange
            var comment = Comment.Create(1, 2, "Test Comment");

            // Act
            var act = () => comment.EnsureCanBeDeletedBy(3, Roles.User);

            // Assert
            act.Should()
                .Throw<UnauthorizedAccessException>()
                .WithMessage("*does not have permission*");
        }

        // State Tests
        [Fact]
        public void CreatedAt_ShouldBeSet_WhenCommentCreated()
        {
            // Act
            var comment = Comment.Create(1, 2, "Test Comment");

            // Assert
            comment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }
    }
}
