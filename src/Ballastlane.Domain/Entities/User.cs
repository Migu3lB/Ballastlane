using Ballastlane.Domain.Exceptions;

namespace Ballastlane.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private User() { }

    public static User Create(string email, string passwordHash, string fullName)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Email is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ValidationException("Full name is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ValidationException("Password hash is required.");

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            FullName = fullName.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public static User FromDatabase(Guid id, string email, string passwordHash, string fullName, DateTime createdAt)
    {
        return new User
        {
            Id = id,
            Email = email,
            PasswordHash = passwordHash,
            FullName = fullName,
            CreatedAt = createdAt
        };
    }
}
