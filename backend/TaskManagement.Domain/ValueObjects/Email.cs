using System.Text.RegularExpressions;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.ValueObjects
{
    /// <summary>
    /// Value object representing a validated email address.
    /// </summary>
    public class Email : IEquatable<Email>
    {
        public string Value { get; private set; }

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email is required");

            email = email.Trim().ToLowerInvariant();

            if (email.Length > 255)
                throw new DomainException("Email cannot exceed 255 characters");

            // Basic email format validation
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
            if (!emailRegex.IsMatch(email))
                throw new DomainException("Invalid email format");

            return new Email(email);
        }

        public override string ToString() => Value;

        public bool Equals(Email? other)
        {
            if (other is null)
                return false;
            return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object? obj) => Equals(obj as Email);

        public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

        public static bool operator ==(Email? left, Email? right) =>
            left?.Equals(right) ?? right is null;

        public static bool operator !=(Email? left, Email? right) => !(left == right);
    }
}
