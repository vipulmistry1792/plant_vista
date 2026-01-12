// PlantVista.API/Models/ReportFilter.cs
namespace PlantVista.API.Models;

public class ReportFilter
{
    public int FilterId { get; set; }
    public int ReportId { get; set; }
    public int? FilterGroupId { get; set; } // For AND/OR grouping
    public string ColumnName { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty; // equals, contains, between, etc.
    public string? Value { get; set; }
    public string? DataType { get; set; }
    public bool IsParameter { get; set; } = false;
    public int? OrderNo { get; set; }

    public ReportMaster? Report { get; set; }
}
