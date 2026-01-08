namespace PlantVista.API.Models.Legacy
{
    public class GraphicalReportMaster
    {
        public int GrId { get; set; }
        public int? RptId { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public string? ChartReq { get; set; }
        public string? ChartType { get; set; }
        public int? SeriesId { get; set; }
        public string? SeriesName { get; set; }
        public string? XValueMember { get; set; }
        public string? YValueMember { get; set; }
        public string? SeriesStatus { get; set; }
        public string? Showlabel { get; set; }
        public string? LabelFontStyle { get; set; }
        public string? LabelBackcolor { get; set; }
        public string? LabelForecolor { get; set; }
        public string? LabelDecimal { get; set; }
        public string? ShowLegend { get; set; }
        public string? LegendText { get; set; }
        public string? LegendFontStyle { get; set; }
        public string? LegendBackColor { get; set; }
        public string? LegendForeColor { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string? ChartBackColor { get; set; }
        public string? ChartGradientStyle { get; set; }
        public string? ChartTitle { get; set; }
        public string? AxisXIntervalAutoMode { get; set; }
        public string? ChartAxisXTitle { get; set; }
        public string? ChartAxisYTitle { get; set; }
    }
}
