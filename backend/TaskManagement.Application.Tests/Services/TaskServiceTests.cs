using FluentAssertions;
using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;
using DomainTask = TaskManagement.Domain.Entities.Task;
using DomainTaskStatus = TaskManagement.Domain.ValueObjects.TaskStatus;
using SystemTask = System.Threading.Tasks.Task;

namespace TaskManagement.Application.Tests.Services
{
    public class TaskServiceTests : TestBase
    {
        private readonly TaskService _taskService;
        private readonly Mock<ITaskRepository> _mockTaskRepository;
        private readonly Mock<IProjectRepository> _mockProjectRepository;

        public TaskServiceTests()
        {
            _mockTaskRepository = new Mock<ITaskRepository>();
            _mockProjectRepository = new Mock<IProjectRepository>();
            MockUnitOfWork.Setup(u => u.Tasks).Returns(_mockTaskRepository.Object);
            MockUnitOfWork.Setup(u => u.Projects).Returns(_mockProjectRepository.Object);
            _taskService = new TaskService(MockUnitOfWork.Object);
        }

        // Create Tests
        [Fact]
        public async SystemTask CreateAsync_ShouldSucceed_WhenValidData()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var createDto = new CreateTaskDto(
                1,
                "Test Task",
                "Test Description",
                Priority.Medium,
                null
            );

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.CreateTaskAsync(
                createDto,
                userId,
                Roles.User.ToString()
            );

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be(createDto.Title);
            result.Description.Should().Be(createDto.Description);
            result.Priority.Should().Be(createDto.Priority.ToString());

            _mockTaskRepository.Verify(
                r => r.AddAsync(It.IsAny<DomainTask>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async SystemTask CreateAsync_ShouldThrowException_WhenProjectNotFound()
        {
            // Arrange
            var createDto = new CreateTaskDto(999, "Task", "Description", Priority.Low, null);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Project?)null);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.CreateTaskAsync(createDto, 1, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<ProjectNotFoundException>();
        }

        [Fact]
        public async SystemTask CreateAsync_ShouldThrowException_WhenUserNotAuthorized()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var createDto = new CreateTaskDto(1, "Task", "Description", Priority.Low, null);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.CreateTaskAsync(createDto, otherUserId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        }

        [Fact]
        public async SystemTask CreateAsync_ShouldSetDefaultStatus_WhenCreated()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var createDto = new CreateTaskDto(1, "Task", "Description", Priority.High, null);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            DomainTask? capturedTask = null;
            _mockTaskRepository
                .Setup(r => r.AddAsync(It.IsAny<DomainTask>(), It.IsAny<CancellationToken>()))
                .Callback<DomainTask, CancellationToken>((t, ct) => capturedTask = t);

            // Act
            await _taskService.CreateTaskAsync(createDto, userId, Roles.User.ToString());

            // Assert
            capturedTask.Should().NotBeNull();
            capturedTask!.Status.Should().Be(DomainTaskStatus.Todo);
        }

        [Fact]
        public async SystemTask CreateAsync_ShouldThrowException_WhenTitleEmpty()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var createDto = new CreateTaskDto(1, "", "Description", Priority.Low, null);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.CreateTaskAsync(createDto, userId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*title*required*");
        }

        // Update Tests
        [Fact]
        public async SystemTask UpdateAsync_ShouldSucceed_WhenUserIsProjectOwner()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(
                1,
                "Old Title",
                "Old Description",
                Priority.Low,
                null,
                null
            );
            SetPrivateProperty(task, "Id", 1);

            var updateDto = new UpdateTaskDto(
                1,
                "New Title",
                "New Description",
                Priority.High,
                null
            );

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.UpdateTaskAsync(
                updateDto,
                userId,
                Roles.User.ToString()
            );

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be(updateDto.Title);
            result.Description.Should().Be(updateDto.Description);
            result.Priority.Should().Be(updateDto.Priority.ToString());

            _mockTaskRepository.Verify(
                r => r.UpdateAsync(It.IsAny<DomainTask>(), It.IsAny<CancellationToken>()),
                Times.Once
            );
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async SystemTask UpdateAsync_ShouldThrowException_WhenTaskNotFound()
        {
            // Arrange
            var updateDto = new UpdateTaskDto(999, "Title", "Description", Priority.Low, null);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((DomainTask?)null);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.UpdateTaskAsync(updateDto, 1, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<TaskNotFoundException>();
        }

        [Fact]
        public async SystemTask UpdateAsync_ShouldThrowException_WhenUserNotAuthorized()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            SetPrivateProperty(task, "Id", 1);

            var updateDto = new UpdateTaskDto(1, "Updated", "Updated", Priority.High, null);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.UpdateTaskAsync(updateDto, otherUserId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        }

        [Fact]
        public async SystemTask UpdateAsync_ShouldSucceed_WhenUserIsAdmin()
        {
            // Arrange
            var ownerId = 1;
            var adminId = 999;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            SetPrivateProperty(task, "Id", 1);

            var updateDto = new UpdateTaskDto(1, "Updated", "Updated", Priority.High, null);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.UpdateTaskAsync(
                updateDto,
                adminId,
                Roles.Admin.ToString()
            );

            // Assert
            result.Should().NotBeNull();
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        // Get Tests
        [Fact]
        public async SystemTask GetByIdAsync_ShouldReturnTask_WhenExists()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(
                1,
                "Test Task",
                "Description",
                Priority.Medium,
                null,
                null
            );
            SetPrivateProperty(task, "Id", 1);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.GetTaskByIdAsync(1, userId, Roles.User.ToString());

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Test Task");
        }

        [Fact]
        public async SystemTask GetByIdAsync_ShouldThrowException_WhenNotFound()
        {
            // Arrange
            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((DomainTask?)null);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.GetTaskByIdAsync(999, 1, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<TaskNotFoundException>();
        }

        [Fact]
        public async SystemTask GetByIdAsync_ShouldThrowException_WhenUserNotAuthorized()
        {
            // Arrange
            var ownerId = 1;
            var otherUserId = 2;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            SetPrivateProperty(task, "Id", 1);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.GetTaskByIdAsync(1, otherUserId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        }

        [Fact]
        public async SystemTask GetTasksByProjectIdAsync_ShouldReturnTasks()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var tasks = new List<DomainTask>
            {
                DomainTask.Create(1, "Task 1", "Description 1", Priority.Low, null, null),
                DomainTask.Create(1, "Task 2", "Description 2", Priority.High, null, null),
            };

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            _mockTaskRepository
                .Setup(r => r.GetByProjectIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(tasks);

            // Act
            var result = await _taskService.GetTasksByProjectIdAsync(
                1,
                userId,
                Roles.User.ToString()
            );

            // Assert
            result.Should().HaveCount(2);
            result.Should().Contain(t => t.Title == "Task 1");
            result.Should().Contain(t => t.Title == "Task 2");
        }

        [Fact]
        public async SystemTask GetTasksByProjectIdAsync_ShouldReturnEmpty_WhenNoTasks()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            _mockTaskRepository
                .Setup(r => r.GetByProjectIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<DomainTask>());

            // Act
            var result = await _taskService.GetTasksByProjectIdAsync(
                1,
                userId,
                Roles.User.ToString()
            );

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async SystemTask GetTasksByProjectIdAsync_ShouldThrowException_WhenUserNotAuthorized()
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
            Func<SystemTask> act = async () =>
                await _taskService.GetTasksByProjectIdAsync(1, otherUserId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<UnauthorizedProjectAccessException>();
        }

        // Status Update Tests
        [Fact]
        public async SystemTask UpdateStatusAsync_ShouldSucceed_WhenValidTransition()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            SetPrivateProperty(task, "Id", 1);

            var statusDto = new UpdateTaskStatusDto(1, DomainTaskStatus.InProgress);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.UpdateTaskStatusAsync(
                statusDto,
                userId,
                Roles.User.ToString()
            );

            // Assert
            result.Should().NotBeNull();
            result.Status.Should().Be(DomainTaskStatus.InProgress.ToString());
            MockUnitOfWork.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once
            );
        }

        [Fact]
        public async SystemTask UpdateStatusAsync_ShouldThrowException_WhenInvalidTransition()
        {
            // Arrange
            var userId = 1;
            var project = Project.Create(userId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            task.TransitionTo(DomainTaskStatus.InProgress, Roles.User);
            task.TransitionTo(DomainTaskStatus.Done, Roles.User);
            SetPrivateProperty(task, "Id", 1);

            var statusDto = new UpdateTaskStatusDto(1, DomainTaskStatus.Todo);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            Func<SystemTask> act = async () =>
                await _taskService.UpdateTaskStatusAsync(statusDto, userId, Roles.User.ToString());

            // Assert
            await act.Should().ThrowAsync<InvalidTaskStatusTransitionException>();
        }

        [Fact]
        public async SystemTask UpdateStatusAsync_ShouldAllowBackwardTransition_WhenUserIsAdmin()
        {
            // Arrange
            var ownerId = 1;
            var adminId = 999;
            var project = Project.Create(ownerId, "Project", "Description");
            SetPrivateProperty(project, "Id", 1);

            var task = DomainTask.Create(1, "Task", "Description", Priority.Low, null, null);
            task.TransitionTo(DomainTaskStatus.InProgress, Roles.Admin);
            task.TransitionTo(DomainTaskStatus.Done, Roles.Admin);
            SetPrivateProperty(task, "Id", 1);

            var statusDto = new UpdateTaskStatusDto(1, DomainTaskStatus.Todo);

            _mockTaskRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mockProjectRepository
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(project);

            // Act
            var result = await _taskService.UpdateTaskStatusAsync(
                statusDto,
                adminId,
                Roles.Admin.ToString()
            );

            // Assert
            result.Should().NotBeNull();
            result.Status.Should().Be(DomainTaskStatus.Todo.ToString());
        }

        // Helper method to set private properties
        private void SetPrivateProperty(object obj, string propertyName, object value)
        {
            var property = obj.GetType().GetProperty(propertyName);
            property?.SetValue(obj, value);
        }
    }
}
