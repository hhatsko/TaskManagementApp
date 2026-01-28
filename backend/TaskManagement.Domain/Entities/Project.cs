using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities
{
    /// <summary>
    /// Represents a project that can contain multiple tasks.
    /// Projects are owned by users and can only be modified by owners or admins.
    /// </summary>
    public class Project
    {
        // Properties with private setters (encapsulation)
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int OwnerId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Navigation properties (read-only)
        public User Owner { get; private set; } = null!;
        private readonly List<Task> _tasks = new();
        public IReadOnlyCollection<Task> Tasks => _tasks.AsReadOnly();

        /// <summary>
        /// Factory method to create a new project with validation.
        /// </summary>
        public static Project Create(int ownerId, string name, string? description)
        {
            // Validate name
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Project name is required");

            if (name.Length > 200)
                throw new DomainException("Project name cannot exceed 200 characters");

            // Validate description
            if (description != null && description.Length > 2000)
                throw new DomainException("Project description cannot exceed 2000 characters");

            return new Project
            {
                OwnerId = ownerId,
                Name = name.Trim(),
                Description = description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
        }

        /// <summary>
        /// Updates project details with validation.
        /// </summary>
        public void UpdateDetails(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Project name is required");

            if (name.Length > 200)
                throw new DomainException("Project name cannot exceed 200 characters");

            if (description != null && description.Length > 2000)
                throw new DomainException("Project description cannot exceed 2000 characters");

            Name = name.Trim();
            Description = description?.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Business rule: Only owners or admins can modify a project.
        /// </summary>
        public void EnsureCanBeModifiedBy(int userId, string? role)
        {
            if (OwnerId != userId && role != Roles.Admin)
            {
                throw new UnauthorizedProjectAccessException(
                    $"User {userId} does not have permission to modify project {Id}"
                );
            }
        }

        /// <summary>
        /// Business rule: Projects have a maximum task limit.
        /// </summary>
        public void AddTask(Task task)
        {
            const int MaxTasksPerProject = 100;

            if (_tasks.Count >= MaxTasksPerProject)
            {
                throw new DomainException($"Project cannot have more than {MaxTasksPerProject} tasks");
            }

            _tasks.Add(task);
            UpdatedAt = DateTime.UtcNow;
        }

        // Private constructor forces use of factory method
        private Project() { }
    }
}
