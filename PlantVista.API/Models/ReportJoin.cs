namespace PlantVista.API.Models;

public class ReportJoin
{
    public int JoinId { get; set; }
    public int ReportId { get; set; }
    public string? JoinType { get; set; }
    public string? LeftAlias { get; set; }
    public string? LeftColumn { get; set; }
    public string? RightAlias { get; set; }
    public string? RightColumn { get; set; }

    public ReportMaster? Report { get; set; }
}
