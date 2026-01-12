// PlantVista.API/Models/ReportTemplate.cs
namespace PlantVista.API.Models;

public class ReportTemplate
{
    public int TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Description { get; set; }
    public string? PreviewImageUrl { get; set; }
    public string? TemplateJson { get; set; } // Complete report configuration
    public bool IsPublic { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
