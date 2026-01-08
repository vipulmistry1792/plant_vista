namespace PlantVista.API.Models.Legacy
{
    public class AutoExportLogMaster
    {
        public int LogId { get; set; }
        public int? RptId { get; set; }
        public string? ReportName { get; set; }
        public string? ScheduleType { get; set; }
        public string? LogStatus { get; set; }
        public DateTime? LogTime { get; set; }
        public string? FullPath { get; set; }
    }
}

