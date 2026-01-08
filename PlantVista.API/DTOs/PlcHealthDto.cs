namespace PlantVista.API.DTOs
{
    public class PlcHealthDto
    {
        public int PlcId { get; set; }
        public bool IsConnected { get; set; }
        public DateTime? LastSuccess { get; set; }
        public DateTime? LastFailure { get; set; }
        public int ConsecutiveFailures { get; set; }
        public string? LastError { get; set; }
    }
}
