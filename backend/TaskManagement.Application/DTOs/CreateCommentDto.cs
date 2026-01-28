
using System.Diagnostics.CodeAnalysis;
namespace TaskManagement.Application.DTOs
{
    /// <summary>
    /// DTO for creating a new comment.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record CreateCommentDto(int TaskId, string Content);
}
