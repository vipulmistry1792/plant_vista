namespace PlantVista.API.Models;

public class UserPermission
{
    public int PermissionId { get; set; }
    public int UserId { get; set; }
    public string MenuKey { get; set; } = string.Empty;
    public bool CanView { get; set; } = true;
    public bool CanEdit { get; set; } = false;

    public User? User { get; set; }
}