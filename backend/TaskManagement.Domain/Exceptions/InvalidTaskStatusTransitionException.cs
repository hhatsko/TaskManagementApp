namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Thrown when attempting an invalid task status transition.
    /// </summary>
    public class InvalidTaskStatusTransitionException : DomainException
    {
        public InvalidTaskStatusTransitionException(string message)
            : base(message) { }
    }
}
