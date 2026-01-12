// PlantVista.API/Models/Role.cs
namespace PlantVista.API.Models;

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty; // Admin, PowerUser, Viewer, Operator
    public string? Description { get; set; }
    public string? PermissionsJson { get; set; } // JSON array of permissions
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> Users { get; set; } = new List<User>();
}