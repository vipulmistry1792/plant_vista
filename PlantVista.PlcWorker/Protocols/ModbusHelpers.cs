namespace PlantVista.PlcWorker.Protocols
{
    public static class ModbusHelpers
    {
        public static ushort Normalize(string address)
            => (ushort)(ushort.Parse(address) % 100000 - 1);

        public static bool ReadBit(ushort value, int bit)
            => (value & (1 << bit)) != 0;
    }
}