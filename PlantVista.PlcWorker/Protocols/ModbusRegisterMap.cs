using PlantVista.PlcWorker.Models;

namespace PlantVista.PlcWorker.Protocols
{
    public class ModbusRegisterMap
    {
        public byte SlaveId { get; set; }
        public ushort StartAddress { get; set; }
        public ushort Count { get; set; }

        public string RegisterType => Tags.First().RegisterType;
        public List<PlcTag> Tags { get; set; } = new();
    }
}
