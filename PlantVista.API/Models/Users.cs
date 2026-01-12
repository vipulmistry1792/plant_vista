// PlantVista.API/Models/Users.cs
namespace PlantVista.API.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Email { get; set; }

    // 🆕 ADD THESE
    public int RoleId { get; set; } = 3; // Default: Viewer
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Role? Role { get; set; }
    public ICollection<UserPermission> Permissions { get; set; } = new List<UserPermission>();
}