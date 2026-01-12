// PlantVista.API/Models/Permission.cs
namespace PlantVista.API.Models;

public class Permission
{
    public int PermissionId { get; set; }
    public string PermissionKey { get; set; } = string.Empty; // reports:view, reports:create, etc.
    public string DisplayName { get; set; } = string.Empty;
    public string? Category { get; set; } // Reports, Users, Settings, PLC
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}