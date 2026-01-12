// PlantVista.API/DTOs/ReportDesignerDto.cs
using System.ComponentModel.DataAnnotations;

namespace PlantVista.API.DTOs;

// ==================== REQUEST DTOs ====================

/// <summary>
/// Request model for saving a complete report definition
/// </summary>
public class SaveReportRequest
{
    public int? ReportId { get; set; } // Null for new, ID for update
    
    [Required(ErrorMessage = "Report name is required")]
    [StringLength(200, ErrorMessage = "Report name cannot exceed 200 characters")]
    public string ReportName { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string? ReportType { get; set; } = "Analytical"; // Analytical, Tabular, Dashboard
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(100)]
    public string? DateTimeColumn { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    [Required]
    public List<ReportDataSourceDto> DataSources { get; set; } = new();
    
    public List<ReportJoinDto> Joins { get; set; } = new();
    
    [Required]
    public List<ReportColumnDto> Columns { get; set; } = new();
    
    public List<ReportFilterDto> Filters { get; set; } = new();
    
    public List<ReportVisualizationDto> Visualizations { get; set; } = new();
    
    [Required]
    public string LayoutJson { get; set; } = "{}"; // React Flow nodes/edges JSON
    
    [StringLength(500)]
    public string? ChangeDescription { get; set; } // For versioning
}

/// <summary>
/// Data source (table) in the report
/// </summary>
public class ReportDataSourceDto
{
    public int? DataSourceId { get; set; }
    
    [Required]
    public int ConnectionId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string SchemaName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string TableName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Alias { get; set; } = string.Empty; // T1, T2, etc.
}

/// <summary>
/// Join between two data sources
/// </summary>
public class ReportJoinDto
{
    public int? JoinId { get; set; }
    
    [Required]
    [StringLength(20)]
    public string JoinType { get; set; } = "INNER"; // INNER, LEFT, RIGHT, FULL
    
    [Required]
    [StringLength(50)]
    public string LeftAlias { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string LeftColumn { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string RightAlias { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string RightColumn { get; set; } = string.Empty;
}

/// <summary>
/// Column in the report
/// </summary>
public class ReportColumnDto
{
    public int? ColumnId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string DataSourceAlias { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string ColumnName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;
    
    public int OrderNo { get; set; }
    
    public int? DecimalPoints { get; set; }
    
    public bool ShowTotal { get; set; }
    
    public int? ColumnWidth { get; set; }
    
    public int? ColorConditionId { get; set; }
    
    public int? TextListCategoryId { get; set; }
    
    [StringLength(20)]
    public string? AggregationType { get; set; } // SUM, AVG, COUNT, MIN, MAX
}

/// <summary>
/// Filter/WHERE condition
/// </summary>
public class ReportFilterDto
{
    public int? FilterId { get; set; }
    
    public int? FilterGroupId { get; set; } // For AND/OR grouping
    
    [Required]
    [StringLength(200)]
    public string ColumnName { get; set; } = string.Empty; // Fully qualified: T1.ColumnName
    
    [Required]
    [StringLength(20)]
    public string Operator { get; set; } = "equals"; // equals, contains, between, >, <, >=, <=, IN, NOT IN
    
    public string? Value { get; set; }
    
    [StringLength(50)]
    public string? DataType { get; set; } // string, int, float, datetime, bool
    
    public bool IsParameter { get; set; } // If true, user provides value at runtime
    
    public int? OrderNo { get; set; }
}

/// <summary>
/// Chart/visualization configuration
/// </summary>
public class ReportVisualizationDto
{
    public int? VisualizationId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string ChartType { get; set; } = "bar"; // bar, line, pie, area, scatter
    
    [StringLength(200)]
    public string? Title { get; set; }
    
    [StringLength(100)]
    public string? XAxisColumn { get; set; }
    
    [StringLength(100)]
    public string? YAxisColumn { get; set; }
    
    [StringLength(100)]
    public string? SeriesColumn { get; set; }
    
    [StringLength(50)]
    public string? ColorScheme { get; set; } = "tailwind-indigo";
    
    public string? ConfigJson { get; set; } // Additional Recharts options
}

/// <summary>
/// Request for previewing a report without saving
/// </summary>
public class PreviewReportRequest
{
    public List<ReportDataSourceDto> DataSources { get; set; } = new();
    public List<ReportJoinDto> Joins { get; set; } = new();
    public List<ReportColumnDto> Columns { get; set; } = new();
    public List<ReportFilterDto> Filters { get; set; } = new();
    public Dictionary<string, object>? Parameters { get; set; } // Parameter values
    public int? PreviewRowLimit { get; set; } = 100;
}

/// <summary>
/// Request for executing a saved report
/// </summary>
public class ExecuteReportRequest
{
    public Dictionary<string, object> Parameters { get; set; } = new();
    public int? RowLimit { get; set; }
    public int? PageNumber { get; set; } = 1;
    public int? PageSize { get; set; } = 100;
}

// ==================== RESPONSE DTOs ====================

/// <summary>
/// Complete report definition (for editing)
/// </summary>
public class ReportDefinitionResponse
{
    public int ReportId { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string? ReportType { get; set; }
    public string? Description { get; set; }
    public string? DateTimeColumn { get; set; }
    public bool IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public List<ReportDataSourceDto> DataSources { get; set; } = new();
    public List<ReportJoinDto> Joins { get; set; } = new();
    public List<ReportColumnDto> Columns { get; set; } = new();
    public List<ReportFilterDto> Filters { get; set; } = new();
    public List<ReportVisualizationDto> Visualizations { get; set; } = new();
    
    public string LayoutJson { get; set; } = "{}";
    public int CurrentVersion { get; set; }
}

/// <summary>
/// Report execution result
/// </summary>
public class ReportExecutionResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<Dictionary<string, object>> Data { get; set; } = new();
    public int RowCount { get; set; }
    public int TotalRows { get; set; } // For pagination
    public double ExecutionTimeMs { get; set; }
    public string? GeneratedSql { get; set; } // For debugging (only in dev)
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Report version history item
/// </summary>
public class ReportVersionResponse
{
    public int VersionId { get; set; }
    public int ReportId { get; set; }
    public int VersionNumber { get; set; }
    public string? ChangeDescription { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsCurrent { get; set; }
}

/// <summary>
/// Report list item (for reports grid)
/// </summary>
public class ReportListItemResponse
{
    public int ReportId { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string? ReportType { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int VersionCount { get; set; }
    public bool HasVisualizations { get; set; }
}
