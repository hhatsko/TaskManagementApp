namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Thrown when a user attempts to access a project they don't have permission for.
    /// </summary>
    public class UnauthorizedProjectAccessException : DomainException
    {
        public UnauthorizedProjectAccessException(string message)
            : base(message) { }
    }
}
