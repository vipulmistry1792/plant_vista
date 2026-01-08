using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantVista.API.Models
{
    [Table("PlcConnections")]
    public class PlcConnection
    {
        [Key]
        public int PlcId { get; set; }

        public string Name { get; set; } = null!;
        public string ProtocolType { get; set; } = null!;

        public string IpAddress { get; set; } = null!;
        public int Port { get; set; }

        public string CpuType { get; set; } = "S71500";
        public int Rack { get; set; }
        public int Slot { get; set; }

        public string? EndpointUrl { get; set; }

        public bool IsActive { get; set; }
    }
}