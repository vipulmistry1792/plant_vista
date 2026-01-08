namespace PlantVista.API.Models;

public class DbConnection
{
    public int ConnectionId { get; set; }
    public string? Name { get; set; }
    public string? ServerName { get; set; }
    public string? DatabaseName { get; set; }
    public string? AuthType { get; set; }
    public string? Username { get; set; }
    public string? EncryptedPassword { get; set; }
    public string DbType { get; set; } = "SQLSERVER";
    public bool IsActive { get; set; } = true;

    public ICollection<ReportDataSource> ReportDataSources { get; set; } = new List<ReportDataSource>();
}
