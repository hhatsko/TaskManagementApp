namespace TaskManagement.Application.DTOs.Responses
{
    /// <summary>
    /// Response DTO for Project entity.
    /// </summary>
    public record ProjectResponseDto(
        int Id,
        string Name,
        string? Description,
        int OwnerId,
        DateTime CreatedAt,
        UserResponseDto Owner
    );
}
