using FCG.Domain.Enums;
using FCG.Domain.ValueObjects;

namespace FCG.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

   
    public ICollection<UserGame> Games { get; private set; } = new List<UserGame>();

    protected User() { }

    private User(string name, string email, string password, UserRole role = UserRole.User)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = Email.Create(email);
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        IsActive = true;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public static User Create(string name, string email, string password)
        => new(name, email, password, UserRole.User);

    public static User CreateAdmin(string name, string email, string password)
        => new(name, email, password, UserRole.Admin);

    public void UpdateProfile(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string currentPassword, string newPassword)
    {
        if (!VerifyPassword(currentPassword))
            throw new InvalidOperationException("Current password is incorrect.");

        PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool VerifyPassword(string password)
        => BCrypt.Net.BCrypt.Verify(password, PasswordHash);

    public void Deactivate() => IsActive = false;

    public void PromoteToAdmin() => Role = UserRole.Admin;

    public bool IsAdmin() => Role == UserRole.Admin;
}
