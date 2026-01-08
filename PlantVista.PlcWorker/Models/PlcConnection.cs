using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantVista.PlcWorker.Models
{
    [Table("PlcConnections")]
    public class PlcConnection
    {
        [Key]   // ✅ PRIMARY KEY (CRITICAL)
        public int PlcId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string ProtocolType { get; set; } = null!;   // S7 | OPCUA | MODBUS= null!;

        [Required]
        [MaxLength(50)]
        public string IpAddress { get; set; } = null!;
        public string CpuType { get; set; } = "S71500";
        public string? EndpointUrl { get; set; }
        public int Port { get; set; }
        public int Rack { get; set; }
        public int Slot { get; set; }

        public bool IsActive { get; set; }
    }
}
