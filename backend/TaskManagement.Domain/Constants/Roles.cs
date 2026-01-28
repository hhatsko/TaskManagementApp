namespace TaskManagement.Domain.Constants
{
    /// <summary>
    /// Defines all user roles in the system.
    /// </summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string User = "User";

        /// <summary>
        /// Validates if a role string is valid.
        /// </summary>
        public static bool IsValid(string? role)
        {
            return role == Admin || role == User;
        }

        /// <summary>
        /// Returns all valid roles.
        /// </summary>
        public static IEnumerable<string> All()
        {
            yield return Admin;
            yield return User;
        }
    }
}
