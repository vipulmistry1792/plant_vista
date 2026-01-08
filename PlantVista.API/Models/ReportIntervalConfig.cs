namespace PlantVista.API.Models;

public class ReportIntervalConfig
{
    public int IntervalId { get; set; }
    public int ReportId { get; set; }
    public int IntervalMinutes { get; set; }
    public string AggregationType { get; set; } = string.Empty;
    public string DateTimeColumn { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ReportMaster? Report { get; set; }
}
