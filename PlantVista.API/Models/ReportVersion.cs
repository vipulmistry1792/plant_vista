// PlantVista.API/Models/ReportVersion.cs
namespace PlantVista.API.Models;

public class ReportVersion
{
    public int VersionId { get; set; }
    public int ReportId { get; set; }
    public int VersionNumber { get; set; }
    public string? ChangeDescription { get; set; }
    public string? ConfigSnapshot { get; set; } // JSON snapshot
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public ReportMaster? Report { get; set; }
}
