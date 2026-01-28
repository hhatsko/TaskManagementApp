using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Entities
{
    /// <summary>
    /// Represents a task within a project.
    /// Tasks follow a workflow: Todo -> InProgress -> Done.
    /// </summary>
    public class Task
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int ProjectId { get; private set; }
        public ValueObjects.TaskStatus Status { get; private set; } = ValueObjects.TaskStatus.Todo;
        public Priority Priority { get; private set; } = Priority.Medium;
        public int? AssignedToId { get; private set; }
        public DateTime? DueDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Navigation properties
        public Project Project { get; private set; } = null!;
        public User? AssignedTo { get; private set; }
        private readonly List<Comment> _comments = new();
        public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

        /// <summary>
        /// Factory method to create a new task.
        /// </summary>
        public static Task Create(
            int projectId,
            string title,
            string? description,
            Priority priority,
            int? assignedToId,
            DateTime? dueDate
        )
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Task title is required");

            if (title.Length > 200)
                throw new DomainException("Task title cannot exceed 200 characters");

            if (description != null && description.Length > 5000)
                throw new DomainException("Task description cannot exceed 5000 characters");

            if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
                throw new DomainException("Due date cannot be in the past");

            return new Task
            {
                ProjectId = projectId,
                Title = title.Trim(),
                Description = description?.Trim(),
                Priority = priority,
                AssignedToId = assignedToId,
                DueDate = dueDate,
                Status = ValueObjects.TaskStatus.Todo,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
        }

        /// <summary>
        /// Business rule: Task status must follow workflow (Todo -> InProgress -> Done).
        /// </summary>
        public void TransitionTo(ValueObjects.TaskStatus newStatus, string? userRole)
        {
            // Business rule: Only admins can move tasks backwards
            if (newStatus < Status && userRole != Roles.Admin)
            {
                throw new InvalidTaskStatusTransitionException(
                    $"Cannot move task from {Status} back to {newStatus}. Only admins can move tasks backwards."
                );
            }

            // Business rule: Cannot skip statuses (unless admin)
            if (newStatus > Status + 1 && userRole != Roles.Admin)
            {
                throw new InvalidTaskStatusTransitionException(
                    $"Cannot skip from {Status} directly to {newStatus}. Tasks must progress through all statuses."
                );
            }

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates task details with validation.
        /// </summary>
        public void UpdateDetails(
            string title,
            string? description,
            Priority priority,
            DateTime? dueDate
        )
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Task title is required");

            if (title.Length > 200)
                throw new DomainException("Task title cannot exceed 200 characters");

            if (description != null && description.Length > 5000)
                throw new DomainException("Task description cannot exceed 5000 characters");

            if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
                throw new DomainException("Due date cannot be in the past");

            Title = title.Trim();
            Description = description?.Trim();
            Priority = priority;
            DueDate = dueDate;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Assigns task to a user.
        /// </summary>
        public void AssignTo(int? userId)
        {
            AssignedToId = userId;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a comment to the task.
        /// </summary>
        public void AddComment(Comment comment)
        {
            _comments.Add(comment);
            UpdatedAt = DateTime.UtcNow;
        }

        // Private constructor forces use of factory method
        private Task() { }
    }
}
