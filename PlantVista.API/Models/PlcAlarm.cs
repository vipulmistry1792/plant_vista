using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantVista.API.Models
{
    [Table("PlcAlarms")]
    public class PlcAlarm
    {
        [Key]
        public long AlarmId { get; set; }

        public int PlcId { get; set; }
        public int? TagId { get; set; }

        public string AlarmType { get; set; } = null!;
        public int Severity { get; set; }
        public string Message { get; set; } = null!;

        public bool IsActive { get; set; }

        public DateTime RaisedAt { get; set; }
        public DateTime? ClearedAt { get; set; }
    }
}
