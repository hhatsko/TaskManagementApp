using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;
using Task = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Tests.Services
{
    public class ProjectServiceTests : TestBase
    {
        private readonly ProjectService _projectService;
        private readonly Mock<IProjectRepository> _mockProjectRepository;

        public ProjectServiceTests()
        {
            _mockProjectRepository = new Mock<IProjectRepository>();
            MockUnitOfWork.Setup(u => u.Projects).Returns(_mockProjectRepository.Object);
            _projectService = new ProjectService(MockUnitOfWork.Object);
        }

        // Create Tests
        [Fact]
        public async Task CreateAsync_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var userId = 1;
            var createDto = new CreateProjectDto("Test Project", "Test Description");

            // Setup GetByIdAsync to return project with Owner
            Project? capturedProject = null;
            _mockProjectRepository
                .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
                .Callback<Project, CancellationToken>((p, ct) => capturedProject = p)
                .ReturnsAsync((Project p, CancellationToken ct) => p);
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (capturedProject != null)
                    {
                        SetPrivateProperty(
                            capturedProject,
                            "Owner",
                            User.Create("owner@example.com", "hash", "Owner", "User")
                        );
                        return capturedProject;
                    }
                    return null;
                });

            // Act
            var result = await _projectService.CreateProjectAsync(createDto, userId);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(createDto.Name);
            result.Description.Should().Be(createDto.Description);
            result.OwnerId.Should().Be(userId);

            _mockProjectRepository.Verify(
                r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task CreateAsync_ShouldSetCurrentUserAsOwner()
        {
            // Arrange
            var userId = 5;
            var createDto = new CreateProjectDto("Project", "Description");

            Project? capturedProject = null;
            _mockProjectRepository
                .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
                .Callback<Project, CancellationToken>((p, ct) => capturedProject = p)
                .ReturnsAsync((Project p, CancellationToken ct) => p);
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (capturedProject != null)
                    {
                        SetPrivateProperty(capturedProject, "Owner", User.Create("owner@example.com", "hash", "Owner", "User"));
                        return capturedProject;
                    }
                    return null;
                });

            // Act
            await _projectService.CreateProjectAsync(createDto, userId);

            // Assert
            capturedProject.Should().NotBeNull();
            capturedProject!.OwnerId.Should().Be(userId);
        }

        [Fact]
        public async Task CreateAsync_ShouldSaveProject_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateProjectDto("Project", "Description");

            // Setup GetByIdAsync to return project with Owner
            Project? capturedProject = null;
            _mockProjectRepository
                .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
                .Callback<Project, CancellationToken>((p, ct) => capturedProject = p)
                .ReturnsAsync((Project p, CancellationToken ct) => p);
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (capturedProject != null)
                    {
                        SetPrivateProperty(
                            capturedProject,
                            "Owner",
                            User.Create("owner@example.com", "hash", "Owner", "User")
                        );
                        return capturedProject;
                    }
                    return null;
                });

            // Act
            await _projectService.CreateProjectAsync(createDto, 1);

            // Assert
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenNameEmpty()
        {
            // Arrange
            var createDto = new CreateProjectDto("", "Description");

            // Act
            Func<Task> act = async () => await _projectService.CreateProjectAsync(createDto, 1);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*name*required*");
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnProjectResponse_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateProjectDto("New Project", "New Description");

            // Setup GetByIdAsync to return project with Owner
            Project? capturedProject = null;
            _mockProjectRepository
                .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
                .Callback<Project, CancellationToken>((p, ct) => capturedProject = p)
                .ReturnsAsync((Project p, CancellationToken ct) => p);
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (capturedProject != null)
                    {
                        SetPrivateProperty(
                            capturedProject,
                            "Owner",
                            User.Create("owner@example.com", "hash", "Owner", "User")
                        );
                        return capturedProject;
                    }
                    return null;
                });

            // Act
            var result = await _projectService.CreateProjectAsync(createDto, 1);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(createDto.Name);
            result.Description.Should().Be(createDto.Description);
        }

        // Update Tests
        [Fact]
        public async Task UpdateAsync_ShouldSucceed_WhenUserIsOwner()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Old Name", "Old Description");
            SetPrivateProperty(project, "Id", 1);
            // Set Owner navigation property
            SetPrivateProperty(
                project,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );

            var updateDto = new UpdateProjectDto(1, "New Name", "New Description");

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _projectService.UpdateProjectAsync(updateDto, userId, Roles.User);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(updateDto.Name);
            result.Description.Should().Be(updateDto.Description);

            _mockProjectRepository.Verify(
                r => r.UpdateAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenUserNotOwner()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);
            SetPrivateProperty(
                project,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );

            var updateDto = new UpdateProjectDto(1, "Updated Name", "Updated Description");

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<Task> act = async () =>
                await _projectService.UpdateProjectAsync(updateDto, otherUserId, Roles.User);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldSucceed_WhenUserIsAdmin()
        {
            // Arrange
            var ownerId = 1;
            var adminId = 999;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);
            SetPrivateProperty(
                project,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );

            var updateDto = new UpdateProjectDto(1, "Updated Name", "Updated Description");

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _projectService.UpdateProjectAsync(updateDto, adminId, Roles.Admin);

            // Assert
            result.Should().NotBeNull();
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            var updateDto = new UpdateProjectDto(999, "Name", "Description");

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Project?)null);

            // Act
            Func<Task> act = async () =>
                await _projectService.UpdateProjectAsync(updateDto, 1, Roles.User);

            // Assert
            await act.Should().ThrowAsync<ProjectNotFoundException>();
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenNameEmpty()
        {
            // Arrange
            var project = Project.Create(1, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var updateDto = new UpdateProjectDto(1, "", "Description");

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<Task> act = async () =>
                await _projectService.UpdateProjectAsync(updateDto, 1, Roles.User);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*name*required*");
        }

        // Get Tests
        [Fact]
        public async Task GetByIdAsync_ShouldReturnProject_WhenExists()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Test Project", "Description");
            SetPrivateProperty(project, "Id", 1);
            SetPrivateProperty(
                project,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _projectService.GetProjectByIdAsync(1, userId, Roles.User);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Test Project");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrowException_WhenNotFound()
        {
            // Arrange
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Project?)null);

            // Act
            Func<Task> act = async () =>
                await _projectService.GetProjectByIdAsync(999, 1, Roles.User);

            // Assert
            await act.Should().ThrowAsync<ProjectNotFoundException>();
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrowException_WhenUserNotAuthorized()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<Task> act = async () =>
                await _projectService.GetProjectByIdAsync(1, otherUserId, Roles.User);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        }

        [Fact]
        public async Task GetUserProjectsAsync_ShouldReturnUserProjects()
        {
            // Arrange
            var userId = 1;
            var project1 = Project.Create(userId, "Project 1", "Description 1");
            SetPrivateProperty(
                project1,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );
            var project2 = Project.Create(userId, "Project 2", "Description 2");
            SetPrivateProperty(
                project2,
                "Owner",
                User.Create("owner@example.com", "hash", "Owner", "User")
            );
            var projects = new List<Project> { project1, project2 };

            _mockProjectRepository
                .Setup(r => r.GetByOwnerIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(projects);

            // Act
            var result = await _projectService.GetUserProjectsAsync(userId);

            // Assert
            result.Should().HaveCount(2);
            result.Should().Contain(p => p.Name == "Project 1");
            result.Should().Contain(p => p.Name == "Project 2");
        }

        [Fact]
        public async Task GetUserProjectsAsync_ShouldReturnEmpty_WhenNoProjects()
        {
            // Arrange
            _mockProjectRepository
                .Setup(r => r.GetByOwnerIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Project>());

            // Act
            var result = await _projectService.GetUserProjectsAsync(1);

            // Assert
            result.Should().BeEmpty();
        }

        // Delete Tests
        [Fact]
        public async Task DeleteAsync_ShouldSucceed_WhenUserIsOwner()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            await _projectService.DeleteProjectAsync(1, userId, Roles.User);

            // Assert
            _mockProjectRepository.Verify(
                r => r.DeleteAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenUserNotOwner()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<Task> act = async () =>
                await _projectService.DeleteProjectAsync(1, otherUserId, Roles.User);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Project?)null);

            // Act
            Func<Task> act = async () =>
                await _projectService.DeleteProjectAsync(999, 1, Roles.User);

            // Assert
            await act.Should().ThrowAsync<ProjectNotFoundException>();
        }

        // Helper method to set private properties
        private void SetPrivateProperty(object obj, string propertyName, object value)
        {
            var property = obj.GetType().GetProperty(propertyName);
            property?.SetValue(obj, value);
        }
    }
}
