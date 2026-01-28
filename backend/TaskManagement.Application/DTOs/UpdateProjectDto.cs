namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// DTO for updating an existing project.
    /// </summary>
    public record UpdateProjectDto(int Id, string Name, string? Description);
}
