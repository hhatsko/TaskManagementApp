namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// DTO for creating a new project.
    /// </summary>
    public record CreateProjectDto(string Name, string? Description);
}
