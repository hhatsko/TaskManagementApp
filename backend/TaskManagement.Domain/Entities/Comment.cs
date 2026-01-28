using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities
{
    /// <summary>
    /// Represents a comment on a task.
    /// Comments are immutable - they cannot be edited, only deleted.
    /// </summary>
    public class Comment
    {
        public int Id { get; private set; }
        public int TaskId { get; private set; }
        public int UserId { get; private set; }
        public string Content { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        public Task Task { get; private set; } = null!;
        public User User { get; private set; } = null!;

        /// <summary>
        /// Factory method to create a new comment.
        /// </summary>
        public static Comment Create(int taskId, int userId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new DomainException("Comment content is required");

            if (content.Length > 2000)
                throw new DomainException("Comment content cannot exceed 2000 characters");

            return new Comment
            {
                TaskId = taskId,
                UserId = userId,
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow,
            };
        }

        /// <summary>
        /// Business rule: Only comment author or admin can delete a comment.
        /// </summary>
        public void EnsureCanBeDeletedBy(int userId, string? role)
        {
            if (UserId != userId && role != Constants.Roles.Admin)
            {
                throw new UnauthorizedAccessException(
                    $"User {userId} does not have permission to delete this comment"
                );
            }
        }

        // Private constructor forces use of factory method
        private Comment() { }
    }
}
