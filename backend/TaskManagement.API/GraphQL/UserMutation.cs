using TaskManagement.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BCrypt.Net;

namespace TaskManagement.API.GraphQL;

public class UserMutation
{
    /// <summary>
    /// Create a new user (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<User> CreateUser(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        string email,
        string password,
        string firstName,
        string lastName,
        string role)
    {
        // Validate inputs
        if (string.IsNullOrWhiteSpace(email) || email.Length > 255)
            throw new GraphQLException("Email must be between 1 and 255 characters");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 128)
            throw new GraphQLException("Password must be between 8 and 128 characters");

        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 100)
            throw new GraphQLException("First name must be between 1 and 100 characters");

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 100)
            throw new GraphQLException("Last name must be between 1 and 100 characters");

        if (role != "Admin" && role != "User")
            throw new GraphQLException("Role must be either 'Admin' or 'User'");

        // Trim inputs
        email = email.Trim();
        firstName = firstName.Trim();
        lastName = lastName.Trim();

        // Check if user already exists
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
        {
            throw new GraphQLException("User with this email already exists");
        }

        // Create new user
        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FirstName = firstName,
            LastName = lastName,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    /// <summary>
    /// Update a user (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<User> UpdateUser(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int id,
        string? email,
        string? password,
        string? firstName,
        string? lastName,
        string? role)
    {
        var user = await context.Users.FindAsync(id)
            ?? throw new GraphQLException($"User with ID {id} not found");

        var adminUserId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // Prevent admin from changing their own role
        if (id == adminUserId && role != null && role != user.Role)
        {
            throw new GraphQLException("You cannot change your own role");
        }

        // Validate and update email
        if (email != null)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 255)
                throw new GraphQLException("Email must be between 1 and 255 characters");

            email = email.Trim();

            // Check for duplicate email
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Id != id);
            if (existingUser != null)
            {
                throw new GraphQLException("Another user with this email already exists");
            }

            user.Email = email;
        }

        // Validate and update password (if provided)
        if (!string.IsNullOrWhiteSpace(password))
        {
            if (password.Length < 8 || password.Length > 128)
                throw new GraphQLException("Password must be between 8 and 128 characters");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Validate and update first name
        if (firstName != null)
        {
            if (string.IsNullOrWhiteSpace(firstName) || firstName.Length > 100)
                throw new GraphQLException("First name must be between 1 and 100 characters");

            user.FirstName = firstName.Trim();
        }

        // Validate and update last name
        if (lastName != null)
        {
            if (string.IsNullOrWhiteSpace(lastName) || lastName.Length > 100)
                throw new GraphQLException("Last name must be between 1 and 100 characters");

            user.LastName = lastName.Trim();
        }

        // Validate and update role
        if (role != null)
        {
            if (role != "Admin" && role != "User")
                throw new GraphQLException("Role must be either 'Admin' or 'User'");

            user.Role = role;
        }

        await context.SaveChangesAsync();

        return user;
    }

    /// <summary>
    /// Delete a user (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<bool> DeleteUser(
        [Service] TaskManagementDbContext context,
        ClaimsPrincipal claimsPrincipal,
        int id)
    {
        var adminUserId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // Prevent admin from deleting themselves
        if (id == adminUserId)
        {
            throw new GraphQLException("You cannot delete your own account");
        }

        var user = await context.Users.FindAsync(id)
            ?? throw new GraphQLException($"User with ID {id} not found");

        // Delete user's projects (cascade)
        var userProjects = await context.Projects.Where(p => p.OwnerId == id).ToListAsync();
        foreach (var project in userProjects)
        {
            // Delete tasks associated with the project
            var projectTasks = await context.Tasks.Where(t => t.ProjectId == project.Id).ToListAsync();
            context.Tasks.RemoveRange(projectTasks);
        }
        context.Projects.RemoveRange(userProjects);

        // Delete tasks assigned to user
        var assignedTasks = await context.Tasks.Where(t => t.AssignedToId == id).ToListAsync();
        context.Tasks.RemoveRange(assignedTasks);

        // Delete user
        context.Users.Remove(user);
        await context.SaveChangesAsync();

        return true;
    }
}
