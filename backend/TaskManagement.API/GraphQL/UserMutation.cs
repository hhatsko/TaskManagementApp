using HotChocolate.Authorization;
using TaskManagement.API.GraphQL.Inputs;
using TaskManagement.Application.DTOs.Responses;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;

namespace TaskManagement.API.GraphQL
{
    [ExtendObjectType("Mutation")]
    public class UserMutation
    {
        /// <summary>
        /// Create a new user (Admin only)
        /// </summary>
        [Authorize("Admin")]
        public async Task<UserResponseDto> CreateUser(
            CreateUserInput input,
            [Service] IAuthService authService,
            [Service] IActivityLogService activityLogService,
            System.Security.Claims.ClaimsPrincipal claimsPrincipal
        )
        {
            var user = await authService.CreateUserAsync(
                new Application.DTOs.CreateUserDto(
                    input.Email,
                    input.Password,
                    input.FirstName,
                    input.LastName,
                    input.Role
                )
            );
            // Log activity (do not log password)
            if (user != null)
            {
                var actingUserId = int.Parse(
                    claimsPrincipal
                        .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                        ?.Value
                        ?? "0"
                );
                await activityLogService.LogAsync(
                    "User",
                    user.Id,
                    "UserCreated",
                    actingUserId,
                    $"{{\"Email\":\"{user.Email}\",\"FirstName\":\"{user.FirstName}\",\"LastName\":\"{user.LastName}\",\"Role\":\"{user.Role}\"}}"
                );
            }
            return user?.ToResponseDto();
        }

        /// <summary>
        /// Update a user (Admin only)
        /// </summary>
        [Authorize("Admin")]
        public async Task<UserResponseDto> UpdateUser(
            UpdateUserInput input,
            [Service] IAuthService authService,
            [Service] IActivityLogService activityLogService,
            System.Security.Claims.ClaimsPrincipal claimsPrincipal
        )
        {
            var user = await authService.UpdateUserAsync(
                new Application.DTOs.UpdateUserDto(
                    input.Id,
                    input.Email,
                    input.Password,
                    input.FirstName,
                    input.LastName,
                    input.Role
                )
            );
            // Log activity (do not log password)
            if (user != null)
            {
                var actingUserId = int.Parse(
                    claimsPrincipal
                        .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                        ?.Value
                        ?? "0"
                );
                await activityLogService.LogAsync(
                    "User",
                    user.Id,
                    "UserUpdated",
                    actingUserId,
                    $"{{\"Email\":\"{user.Email}\",\"FirstName\":\"{user.FirstName}\",\"LastName\":\"{user.LastName}\",\"Role\":\"{user.Role}\"}}"
                );
            }
            return user?.ToResponseDto();
        }

        /// <summary>
        /// Delete a user (Admin only)
        /// </summary>
        [Authorize("Admin")]
        public async Task<bool> DeleteUser(
            int id,
            [Service] IAuthService authService,
            [Service] IActivityLogService activityLogService,
            System.Security.Claims.ClaimsPrincipal claimsPrincipal
        )
        {
            var actingUserId = int.Parse(
                claimsPrincipal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? "0"
            );
            if (id == actingUserId)
            {
                throw new GraphQLException("You cannot delete your own user account.");
            }
            var result = await authService.DeleteUserAsync(id);
            if (result)
            {
                await activityLogService.LogAsync("User", id, "UserDeleted", actingUserId, "{}");
            }
            return result;
        }
    }
}
