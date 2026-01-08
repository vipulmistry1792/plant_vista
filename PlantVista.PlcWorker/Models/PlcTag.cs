using PlantVista.PlcWorker.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantVista.API.Models
{
    [Table("PlcTags")]
    public class PlcTag
    {
        [Key]
        public int TagId { get; set; }

        public int PlcId { get; set; }
        public string TagName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public int PollingIntervalMs { get; set; }

        public bool IsLoggingEnabled { get; set; }

        // 🔥 MODBUS
        public string RegisterType { get; set; } = "HOLDING";
        public byte SlaveId { get; set; }
        public double ScaleFactor { get; set; }
        public double Offset { get; set; }

        [ForeignKey(nameof(PlcId))]
        public PlcConnection? PlcConnection { get; set; }
    }
}
