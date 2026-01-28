using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings
{
    /// <summary>
    /// Extension methods for mapping domain entities to Response DTOs.
    /// </summary>
    public static class EntityMappingExtensions
    {
        /// <summary>
        /// Maps User entity to UserResponseDto.
        /// </summary>
        public static UserResponseDto ToResponseDto(this User user)
        {
            return new UserResponseDto(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Role,
                user.CreatedAt
            );
        }

        /// <summary>
        /// Maps Project entity to ProjectResponseDto.
        /// </summary>
        public static ProjectResponseDto ToResponseDto(this Project project)
        {
            return new ProjectResponseDto(
                project.Id,
                project.Name,
                project.Description,
                project.OwnerId,
                project.CreatedAt,
                project.Owner.ToResponseDto()
            );
        }

        /// <summary>
        /// Maps Task entity to TaskResponseDto.
        /// </summary>
        public static TaskResponseDto ToResponseDto(this Domain.Entities.Task task)
        {
            return new TaskResponseDto(
                task.Id,
                task.ProjectId,
                task.Title,
                task.Description,
                task.Status.ToString(),
                task.Priority.ToString(),
                task.AssignedToId,
                task.DueDate,
                task.CreatedAt
            );
        }

        /// <summary>
        /// Maps Comment entity to CommentResponseDto.
        /// </summary>
        public static CommentResponseDto ToResponseDto(this Comment comment)
        {
            return new CommentResponseDto(
                comment.Id,
                comment.TaskId,
                comment.UserId,
                comment.Content,
                comment.CreatedAt
            );
        }
    }
}
