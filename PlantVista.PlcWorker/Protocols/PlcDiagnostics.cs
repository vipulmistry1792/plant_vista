namespace PlantVista.PlcWorker.Protocols
{
    public class PlcDiagnostics
    {
        public bool IsConnected { get; set; }
        public DateTime? LastSuccess { get; set; }
        public DateTime? LastFailure { get; set; }
        public int ConsecutiveFailures { get; set; }
        public string? LastError { get; set; }
    }
}