namespace TaskManagement.Application.DTOs.Responses
{
    /// <summary>
    /// Response DTO for authentication (login/register).
    /// </summary>
    public record AuthResponseDto(string Token, UserResponseDto User);
}
