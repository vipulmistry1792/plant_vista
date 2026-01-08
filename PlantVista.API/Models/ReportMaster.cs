namespace PlantVista.API.Models;

public class ReportMaster
{
    public int ReportId { get; set; }
    public string? ReportName { get; set; }
    public string? ReportType { get; set; }
    public string? DateTimeColumn { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ReportDataSource> DataSources { get; set; } = new List<ReportDataSource>();
    public ICollection<ReportJoin> Joins { get; set; } = new List<ReportJoin>();
    public ICollection<ReportColumn> Columns { get; set; } = new List<ReportColumn>();
    public ICollection<ReportIntervalConfig> IntervalConfigs { get; set; } = new List<ReportIntervalConfig>();
    public ICollection<AutoExportConfig> AutoExports { get; set; } = new List<AutoExportConfig>();
}
