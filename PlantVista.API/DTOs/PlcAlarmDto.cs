namespace PlantVista.API.DTOs
{
    public class PlcAlarmDto
    {
        public long AlarmId { get; set; }
        public string AlarmType { get; set; } = "";
        public int Severity { get; set; }
        public string Message { get; set; } = "";
        public bool IsActive { get; set; }
        public DateTime RaisedAt { get; set; }
    }
}
