namespace PlantVista.API.Models;

public class ReportMaster
{
    public int ReportId { get; set; }
    public string? ReportName { get; set; }
    public string? ReportType { get; set; }
    public string? DateTimeColumn { get; set; }
    public bool IsActive { get; set; } = true;

    // 🆕 NEW: Store visual layout configuration
    public string? LayoutJson { get; set; }
    // 🆕 NEW: Audit columns
    public string? CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // 🆕 NEW: Soft delete
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    // 🆕 NEW: Store description for template library
    public string? Description { get; set; }
    public ICollection<ReportDataSource> DataSources { get; set; } = new List<ReportDataSource>();
    public ICollection<ReportJoin> Joins { get; set; } = new List<ReportJoin>();
    public ICollection<ReportColumn> Columns { get; set; } = new List<ReportColumn>();
    public ICollection<ReportIntervalConfig> IntervalConfigs { get; set; } = new List<ReportIntervalConfig>();
    public ICollection<AutoExportConfig> AutoExports { get; set; } = new List<AutoExportConfig>();
    // 🆕 NEW: Navigation properties
    public ICollection<ReportFilter>? Filters { get; set; }
    public ICollection<ReportVisualization>? Visualizations { get; set; }
    public ICollection<ReportVersion>? Versions { get; set; }
}
