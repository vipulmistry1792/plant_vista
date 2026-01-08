namespace PlantVista.API.Models;

public class ReportColumn
{
    public int ColumnId { get; set; }
    public int ReportId { get; set; }
    public string? DataSourceAlias { get; set; }
    public string? ColumnName { get; set; }
    public string? DisplayName { get; set; }
    public int? OrderNo { get; set; }
    public int? DecimalPoints { get; set; }
    public bool ShowTotal { get; set; }
    public int? ColumnWidth { get; set; }
    public int? ColorConditionId { get; set; }
    public int? TextListCategoryId { get; set; }
    public string? AggregationType { get; set; }

    public ReportMaster? Report { get; set; }
    public ColorCondition? ColorCondition { get; set; }
    public TextListCategory? TextListCategory { get; set; }
}
