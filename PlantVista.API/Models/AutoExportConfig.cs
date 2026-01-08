namespace PlantVista.API.Models;

public class AutoExportConfig
{
    public int ExportId { get; set; }
    public int ReportId { get; set; }
    public string? Format { get; set; }
    public string? ScheduleType { get; set; }
    public string? ScheduleValue { get; set; }
    public string? OutputPath { get; set; }
    public bool EmailEnabled { get; set; }

    public ReportMaster? Report { get; set; }
}
