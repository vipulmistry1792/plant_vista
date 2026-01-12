// PlantVista.API/Models/ReportVisualization.cs
namespace PlantVista.API.Models;

public class ReportVisualization
{
    public int VisualizationId { get; set; }
    public int ReportId { get; set; }
    public string ChartType { get; set; } = string.Empty; // bar, line, pie, etc.
    public string? Title { get; set; }
    public string? XAxisColumn { get; set; }
    public string? YAxisColumn { get; set; }
    public string? SeriesColumn { get; set; }
    public string? ColorScheme { get; set; }
    public string? ConfigJson { get; set; } // Additional chart options

    public ReportMaster? Report { get; set; }
}
