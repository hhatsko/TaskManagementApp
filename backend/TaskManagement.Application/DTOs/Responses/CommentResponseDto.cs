namespace TaskManagement.Application.DTOs.Responses
{
    /// <summary>
    /// Response DTO for Comment entity.
    /// </summary>
    public record CommentResponseDto(
        int Id,
        int TaskId,
        int UserId,
        string Content,
        DateTime CreatedAt
    );
}
