// PlantVista.API/Models/ReportSchedule.cs
namespace PlantVista.API.Models;

public class ReportSchedule
{
    public int ScheduleId { get; set; }
    public int ReportId { get; set; }
    public string Frequency { get; set; } = string.Empty; // Hourly, Daily, Weekly, Monthly
    public string? CronExpression { get; set; }
    public string? Recipients { get; set; } // JSON array of emails
    public string Format { get; set; } = "PDF"; // PDF, Excel, CSV
    public bool IsActive { get; set; } = true;
    public DateTime? LastRunAt { get; set; }
    public DateTime? NextRunAt { get; set; }

    public ReportMaster? Report { get; set; }
}
