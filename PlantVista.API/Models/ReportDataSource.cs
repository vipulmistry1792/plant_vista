namespace PlantVista.API.Models;

public class ReportDataSource
{
    public int DataSourceId { get; set; }
    public int ReportId { get; set; }
    public int ConnectionId { get; set; }
    public string? SchemaName { get; set; }
    public string? TableName { get; set; }
    public string? Alias { get; set; }

    public ReportMaster? Report { get; set; }
    public DbConnection? Connection { get; set; }
}
