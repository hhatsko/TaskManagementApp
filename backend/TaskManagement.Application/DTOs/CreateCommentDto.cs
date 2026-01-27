namespace TaskManagement.Application.DTOs;

/// <summary>
/// DTO for creating a new comment.
/// </summary>
public record CreateCommentDto(
    int TaskId,
    string Content
);
