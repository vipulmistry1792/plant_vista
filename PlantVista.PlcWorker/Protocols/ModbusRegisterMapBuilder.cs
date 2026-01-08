using PlantVista.PlcWorker.Models;

namespace PlantVista.PlcWorker.Protocols
{
    public static class ModbusRegisterMapBuilder
    {
        public static IEnumerable<ModbusRegisterMap> Build(IEnumerable<PlcTag> tags)
        {
            return tags
                .GroupBy(t => t.SlaveId)
                .SelectMany(g =>
                {
                    var ordered = g.OrderBy(t => ModbusHelpers.Normalize(t.Address)).ToList();
                    var maps = new List<ModbusRegisterMap>();
                    ModbusRegisterMap? current = null;

                    foreach (var tag in ordered)
                    {
                        ushort addr = ModbusHelpers.Normalize(tag.Address);

                        if (current == null || addr > current.StartAddress + current.Count)
                        {
                            current = new ModbusRegisterMap
                            {
                                SlaveId = tag.SlaveId,
                                StartAddress = addr,
                                Count = 1
                            };
                            maps.Add(current);
                        }
                        else
                        {
                            current.Count++;
                        }

                        current.Tags.Add(tag);
                    }

                    return maps;
                });
        }
    }
}