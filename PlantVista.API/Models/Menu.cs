namespace PlantVista.API.Models;

public class Menu
{
    public int MenuId { get; set; }
    public string? Name { get; set; }
    public int? Level { get; set; }
    public int? ParentMenuId { get; set; }
    public int? ReportId { get; set; }

    public Menu? ParentMenu { get; set; }
    public ICollection<Menu> ChildMenus { get; set; } = new List<Menu>();
    public ReportMaster? Report { get; set; }
}
