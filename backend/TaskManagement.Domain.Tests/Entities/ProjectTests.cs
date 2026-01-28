using FluentAssertions;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Entities
{
    public class ProjectTests : TestBase
    {
        // Factory Method Tests
        [Fact]
        public void Create_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var ownerId = 1;
            var name = "Test Project";
            var description = "Test Description";

            // Act
            var project = Project.Create(ownerId, name, description);

            // Assert
            project.Should().NotBeNull();
            project.OwnerId.Should().Be(ownerId);
            project.Name.Should().Be(name);
            project.Description.Should().Be(description);
            project.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            project.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Create_ShouldSucceed_WhenDescriptionNull()
        {
            // Arrange
            var ownerId = 1;
            var name = "Test Project";

            // Act
            var project = Project.Create(ownerId, name, null);

            // Assert
            project.Description.Should().BeNull();
        }

        [Fact]
        public void Create_ShouldThrowException_WhenNameEmpty()
        {
            // Act
            var act = () => Project.Create(1, "", "Description");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Project name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenNameNull()
        {
            // Act
            var act = () => Project.Create(1, null!, "Description");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Project name*required*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenNameTooLong()
        {
            // Arrange
            var longName = new string('a', 201);

            // Act
            var act = () => Project.Create(1, longName, "Description");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Project name*exceed*200*");
        }

        [Fact]
        public void Create_ShouldThrowException_WhenDescriptionTooLong()
        {
            // Arrange
            var longDescription = new string('a', 2001);

            // Act
            var act = () => Project.Create(1, "Project", longDescription);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*description*exceed*2000*");
        }

        [Fact]
        public void Create_ShouldTrimWhitespace_WhenNameHasSpaces()
        {
            // Act
            var project = Project.Create(1, "  Test Project  ", "Description");

            // Assert
            project.Name.Should().Be("Test Project");
        }

        [Fact]
        public void Create_ShouldTrimWhitespace_WhenDescriptionHasSpaces()
        {
            // Act
            var project = Project.Create(1, "Project", "  Test Description  ");

            // Assert
            project.Description.Should().Be("Test Description");
        }

        // Business Logic Tests
        [Fact]
        public void UpdateDetails_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var project = Project.Create(1, "Old Name", "Old Description");
            var oldUpdatedAt = project.UpdatedAt;
            System.Threading.Thread.Sleep(10);

            // Act
            project.UpdateDetails("New Name", "New Description");

            // Assert
            project.Name.Should().Be("New Name");
            project.Description.Should().Be("New Description");
            project.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenNameEmpty()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");

            // Act
            var act = () => project.UpdateDetails("", "Description");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Project name*required*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenNameTooLong()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");
            var longName = new string('a', 201);

            // Act
            var act = () => project.UpdateDetails(longName, "Description");

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Project name*exceed*200*");
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenDescriptionTooLong()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");
            var longDescription = new string('a', 2001);

            // Act
            var act = () => project.UpdateDetails("Project", longDescription);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*description*exceed*2000*");
        }

        [Fact]
        public void EnsureCanBeModifiedBy_ShouldSucceed_WhenUserIsOwner()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");

            // Act
            var act = () => project.EnsureCanBeModifiedBy(1, Roles.User);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureCanBeModifiedBy_ShouldSucceed_WhenUserIsAdmin()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");

            // Act
            var act = () => project.EnsureCanBeModifiedBy(999, Roles.Admin);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureCanBeModifiedBy_ShouldThrowException_WhenUserIsNotOwnerOrAdmin()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");

            // Act
            var act = () => project.EnsureCanBeModifiedBy(2, Roles.User);

            // Assert
            act.Should()
                .Throw<UnauthorizedProjectAccessException>()
                .WithMessage("*does not have permission*");
        }

        // State Tests
        [Fact]
        public void Tasks_ShouldBeInitializedEmpty_WhenProjectCreated()
        {
            // Act
            var project = Project.Create(1, "Project", "Description");

            // Assert
            project.Tasks.Should().BeEmpty();
        }

        [Fact]
        public void CreatedAt_ShouldBeSet_WhenProjectCreated()
        {
            // Act
            var project = Project.Create(1, "Project", "Description");

            // Assert
            project.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdatedAt_ShouldBeSet_WhenProjectCreated()
        {
            // Act
            var project = Project.Create(1, "Project", "Description");

            // Assert
            project.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdatedAt_ShouldChange_WhenDetailsUpdated()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");
            var oldUpdatedAt = project.UpdatedAt;
            System.Threading.Thread.Sleep(10);

            // Act
            project.UpdateDetails("New Name", "New Description");

            // Assert
            project.UpdatedAt.Should().BeAfter(oldUpdatedAt);
        }
    }
}
