namespace TaskManagement.Application.DTOs.Responses
{
    /// <summary>
    /// Response DTO for Task entity.
    /// </summary>
    public record TaskResponseDto(
        int Id,
        int ProjectId,
        string Title,
        string? Description,
        string Status,
        string Priority,
        int? AssignedToId,
        DateTime? DueDate,
        DateTime CreatedAt
    );
}
