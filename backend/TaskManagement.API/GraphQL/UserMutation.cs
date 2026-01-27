using TaskManagement.Infrastructure.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.ValueObjects;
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

        // Check if user already exists (search by email value)
        var existingUser = await context.Users
            .Where(u => u.Email.Value == email.ToLower())
            .FirstOrDefaultAsync();
        if (existingUser != null)
        {
            throw new GraphQLException("User with this email already exists");
        }

        // Use domain factory method to create user
        var user = User.Create(
            email,
            BCrypt.Net.BCrypt.HashPassword(password),
            firstName,
            lastName,
            role);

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

        // Prepare values for domain update (use current values if not provided)
        var newFirstName = firstName ?? user.FirstName;
        var newLastName = lastName ?? user.LastName;
        var newEmail = email ?? user.Email.Value;

        // Update user details using domain method
        user.UpdateDetails(newFirstName, newLastName, newEmail);

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(password))
        {
            if (password.Length < 8 || password.Length > 128)
                throw new GraphQLException("Password must be between 8 and 128 characters");

            user.UpdatePassword(BCrypt.Net.BCrypt.HashPassword(password));
        }

        // Update role if provided
        if (role != null)
        {
            user.ChangeRole(role, adminUserId);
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
