using Raiva.Domain.Common;

namespace Raiva.Domain.Identity;

public class AdminUser : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public AdminRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    private AdminUser()
    {
    }

    public static AdminUser Create(string email, string passwordHash, string displayName, AdminRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Admin email must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Admin password hash must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new DomainException("Admin display name must not be empty.");
        }

        return new AdminUser
        {
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            DisplayName = displayName.Trim(),
            Role = role,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void ChangePasswordHash(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
        {
            throw new DomainException("Admin password hash must not be empty.");
        }

        PasswordHash = newPasswordHash;
    }

    public void RecordLogin() => LastLoginAt = DateTimeOffset.UtcNow;

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
