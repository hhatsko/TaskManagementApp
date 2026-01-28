namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Thrown when a requested project cannot be found.
    /// </summary>
    public class ProjectNotFoundException : DomainException
    {
        public int ProjectId { get; }

        public ProjectNotFoundException(int projectId)
            : base($"Project with ID {projectId} was not found")
        {
            ProjectId = projectId;
        }
    }
}
