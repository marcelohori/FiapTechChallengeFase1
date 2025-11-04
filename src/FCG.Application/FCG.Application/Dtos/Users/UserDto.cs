using FCG.Domain.Entities;

namespace FCG.Application.DTOs.Users;

public class UserDto
{
    public Guid Id { get; }
    public string Name { get; }
    public string Email { get; }
    public string Role { get; }
    public bool IsActive { get; }
    public DateTime CreatedAt { get; }

    public UserDto(User user)
    {
        Id = user.Id;
        Name = user.Name;
        Email = user.Email.Value;
        Role = user.Role.ToString();
        IsActive = user.IsActive;
        CreatedAt = user.CreatedAt;
    }
}
