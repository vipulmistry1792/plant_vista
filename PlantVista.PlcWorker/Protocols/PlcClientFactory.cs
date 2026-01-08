using PlantVista.PlcWorker.Models;

namespace PlantVista.PlcWorker.Protocols
{
    public static class PlcClientFactory
    {
        public static IPlcClient Create(PlcConnection plc)
        {
            return plc.ProtocolType switch
            {
                "MODBUS" => new ModbusPlcClient(plc.IpAddress, plc.Port),
                "S7" => new S7PlcClient(plc.IpAddress, plc.Rack, plc.Slot, plc.CpuType),
                "OPCUA" => new OpcUaPlcClient(plc.EndpointUrl),
                _ => throw new NotSupportedException($"Protocol {plc.ProtocolType} not supported")
            };
        }
    }
}
