using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantVista.API.Models
{
    [Table("PlcHealthLogs")]
    public class PlcHealthLog
    {
        [Key]
        public long HealthId { get; set; }

        public int PlcId { get; set; }
        public bool IsConnected { get; set; }

        public DateTime? LastSuccess { get; set; }
        public DateTime? LastFailure { get; set; }

        public int ConsecutiveFailures { get; set; }

        public string? LastError { get; set; }

        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    }
}