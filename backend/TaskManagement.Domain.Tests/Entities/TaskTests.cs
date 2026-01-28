using FluentAssertions;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;
using DomainTask = TaskManagement.Domain.Entities.Task;
using DomainTaskStatus = TaskManagement.Domain.ValueObjects.TaskStatus;

namespace TaskManagement.Domain.Tests.Entities
{
    public class TaskTests : TestBase
    {
        // Factory Method Tests
        [Fact]
        public void Create_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var projectId = 1;
            var title = "Test Task";
            var description = "Test Description";
            var priority = Priority.Medium;
            var assignedToId = 2;
            var dueDate = DateTime.UtcNow.AddDays(7);

            // Act
            var task = DomainTask.Create(
                projectId,
                title,
                description,
                priority,
                assignedToId,
                dueDate
            );

            // Assert
            task.Should().NotBeNull();
            task.ProjectId.Should().Be(projectId);
            task.Title.Should().Be(title);
            task.Description.Should().Be(description);
            task.Priority.Should().Be(priority);
            task.AssignedToId.Should().Be(assignedToId);
            task.DueDate.Should().BeCloseTo(dueDate, TimeSpan.FromSeconds(1));
            task.Status.Should().Be(DomainTaskStatus.Todo);
            task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            task.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Create_ShouldSucceed_WhenDescriptionNull()
        {
            // Act
            var task = DomainTask.Create(1, "Task", null, Priority.Low, null, null);

            // Assert
            task.Description.Should().BeNull();
        }

        [Fact]
        public void Create_ShouldSucceed_WhenAssignedToNull()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);

            // Assert
            task.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void Create_ShouldSucceed_WhenDueDateNull()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Assert
            task.DueDate.Should().BeNull();
        }

        [Fact]
        public void Create_ShouldThrowException_WhenTitleEmpty()
        {
            // Act
            var act = () => DomainTask.Create(1, "", "Description", Priority.Low, 1, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Task title*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenTitleNull()
        {
            // Act
            var act = () => DomainTask.Create(1, null!, "Description", Priority.Low, 1, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Task title*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenTitleTooLong()
        {
            // Arrange
            var longTitle = new string('a', 201);

            // Act
            var act = () => DomainTask.Create(1, longTitle, "Description", Priority.Low, 1, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Task title*exceed*200*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenDescriptionTooLong()
        {
            // Arrange
            var longDescription = new string('a', 5001);

            // Act
            var act = () => DomainTask.Create(1, "Task", longDescription, Priority.Low, 1, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*description*exceed*5000*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenDueDateInPast()
        {
            // Arrange
            var pastDate = DateTime.UtcNow.AddDays(-1);

            // Act
            var act = () => DomainTask.Create(1, "Task", "Description", Priority.Low, 1, pastDate);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Due date*cannot be in the past*");
        }

        // Status Transition Tests
        [Fact]
        public void TransitionTo_ShouldSucceed_WhenMovingForward()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);
            var oldUpdatedAt = task.UpdatedAt;
            Thread.Sleep(10);

            // Act
            task.TransitionTo(DomainTaskStatus.InProgress, Roles.User);

            // Assert
            task.Status.Should().Be(DomainTaskStatus.InProgress);
            task.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void TransitionTo_ShouldSucceed_WhenAdminMovesBackward()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);
            task.TransitionTo(DomainTaskStatus.Done, Roles.Admin);

            // Act
            task.TransitionTo(DomainTaskStatus.Todo, Roles.Admin);

            // Assert
            task.Status.Should().Be(DomainTaskStatus.Todo);
        }

        [Fact]
        public void TransitionTo_ShouldThrowException_WhenUserMovesBackward()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);
            task.TransitionTo(DomainTaskStatus.InProgress, Roles.User);

            // Act
            var act = () => task.TransitionTo(DomainTaskStatus.Todo, Roles.User);

            // Assert
            act.Should()
                .Throw<InvalidTaskStatusTransitionException>()
                .WithMessage("*Cannot move task from*back to*");
        }

        [Fact]
        public void TransitionTo_ShouldSucceed_WhenAdminSkipsStatus()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Act
            task.TransitionTo(DomainTaskStatus.Done, Roles.Admin);

            // Assert
            task.Status.Should().Be(DomainTaskStatus.Done);
        }

        [Fact]
        public void TransitionTo_ShouldThrowException_WhenUserSkipsStatus()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Act
            var act = () => task.TransitionTo(DomainTaskStatus.Done, Roles.User);

            // Assert
            act.Should()
                .Throw<InvalidTaskStatusTransitionException>()
                .WithMessage("*Cannot skip from*directly to*");
        }

        // Update Details Tests
        [Fact]
        public void UpdateDetails_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var task = DomainTask.Create(1, "Old Title", "Old Description", Priority.Low, 1, null);
            var oldUpdatedAt = task.UpdatedAt;
            Thread.Sleep(10);
            var newDueDate = DateTime.UtcNow.AddDays(5);

            // Act
            task.UpdateDetails("New Title", "New Description", Priority.High, newDueDate);

            // Assert
            task.Title.Should().Be("New Title");
            task.Description.Should().Be("New Description");
            task.Priority.Should().Be(Priority.High);
            task.DueDate.Should().BeCloseTo(newDueDate, TimeSpan.FromSeconds(1));
            task.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenTitleEmpty()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Act
            var act = () => task.UpdateDetails("", "Description", Priority.Low, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Task title*required*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenTitleTooLong()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);
            var longTitle = new string('a', 201);

            // Act
            var act = () => task.UpdateDetails(longTitle, "Description", Priority.Low, null);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Task title*exceed*200*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenDueDateInPast()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);
            var pastDate = DateTime.UtcNow.AddDays(-1);

            // Act
            var act = () => task.UpdateDetails("Task", "Description", Priority.Low, pastDate);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Due date*cannot be in the past*");
        }

        // Assignment Tests
        [Fact]
        public void AssignTo_ShouldSucceed_WhenValidUserId()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            var oldUpdatedAt = task.UpdatedAt;
            Thread.Sleep(10);

            // Act
            task.AssignTo(5);

            // Assert
            task.AssignedToId.Should().Be(5);
            task.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void AssignTo_ShouldSucceed_WhenUnassigning()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 2, null);

            // Act
            task.AssignTo(null);

            // Assert
            task.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void AssignTo_ShouldUpdateTimestamp()
        {
            // Arrange
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            var oldUpdatedAt = task.UpdatedAt;
            Thread.Sleep(10);

            // Act
            task.AssignTo(3);

            // Assert
            task.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        // Comment Tests
        [Fact]
        public void Comments_ShouldBeInitializedEmpty_WhenTaskCreated()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Assert
            task.Comments.Should().BeEmpty();
        }

        // State Tests
        [Fact]
        public void CreatedAt_ShouldBeSet_WhenTaskCreated()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Assert
            task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdatedAt_ShouldBeSet_WhenTaskCreated()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Assert
            task.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Status_ShouldBeTodo_WhenTaskCreated()
        {
            // Act
            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, 1, null);

            // Assert
            task.Status.Should().Be(DomainTaskStatus.Todo);
        }
    }
}
