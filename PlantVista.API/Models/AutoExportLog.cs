namespace PlantVista.API.Models;

public class AutoExportLog
{
    public int LogId { get; set; }
    public int? ExportId { get; set; }
    public DateTime? RunTime { get; set; }
    public string? Status { get; set; }
    public string? OutputFile { get; set; }
    public string? ErrorMessage { get; set; }

    public AutoExportConfig? Export { get; set; }
}
