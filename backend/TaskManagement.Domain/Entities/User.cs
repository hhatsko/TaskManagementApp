using TaskManagement.Domain.Constants;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Entities
{
    /// <summary>
    /// Represents a user in the system.
    /// Users can own projects, be assigned tasks, and have roles.
    /// </summary>
    public class User
    {
        public int Id { get; private set; }
        public Email Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Role { get; private set; } = Roles.User;
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Navigation properties
        private readonly List<Project> _ownedProjects = new();
        public IReadOnlyCollection<Project> OwnedProjects => _ownedProjects.AsReadOnly();

        private readonly List<Task> _assignedTasks = new();
        public IReadOnlyCollection<Task> AssignedTasks => _assignedTasks.AsReadOnly();

        /// <summary>
        /// Factory method to create a new user.
        /// </summary>
        public static User Create(
            string email,
            string passwordHash,
            string firstName,
            string lastName,
            string role = Roles.User
        )
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("First name is required");

            if (firstName.Length > 100)
                throw new DomainException("First name cannot exceed 100 characters");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("Last name is required");

            if (lastName.Length > 100)
                throw new DomainException("Last name cannot exceed 100 characters");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new DomainException("Password hash is required");

            if (role != Roles.Admin && role != Roles.User)
                throw new DomainException(
                    $"Invalid role: {role}. Must be '{Roles.Admin}' or '{Roles.User}'"
                );

            return new User
            {
                Email = Email.Create(email),
                PasswordHash = passwordHash,
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Role = role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
        }

        /// <summary>
        /// Updates user details.
        /// </summary>
        public void UpdateDetails(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("First name is required");

            if (firstName.Length > 100)
                throw new DomainException("First name cannot exceed 100 characters");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("Last name is required");

            if (lastName.Length > 100)
                throw new DomainException("Last name cannot exceed 100 characters");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = Email.Create(email);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes user's role. Only admins can change roles.
        /// </summary>
        public void ChangeRole(string newRole, int performedByUserId)
        {
            if (newRole != Roles.Admin && newRole != Roles.User)
                throw new DomainException($"Invalid role: {newRole}");

            // Business rule: Users cannot change their own role
            if (Id == performedByUserId)
                throw new DomainException("Users cannot change their own role");

            Role = newRole;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates password hash.
        /// </summary>
        public void UpdatePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new DomainException("Password hash is required");

            PasswordHash = newPasswordHash;
            UpdatedAt = DateTime.UtcNow;
        }

        // Private constructor forces use of factory method
        private User() { }
    }
}
