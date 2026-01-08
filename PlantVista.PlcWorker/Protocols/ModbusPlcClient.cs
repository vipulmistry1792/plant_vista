using Modbus.Device;
using PlantVista.PlcWorker.Models;
using System.Net.Sockets;

namespace PlantVista.PlcWorker.Protocols
{
    public class ModbusPlcClient : IPlcClient
    {
        private TcpClient? _tcp;
        private ModbusIpMaster? _master;
        private readonly string _ip;
        private readonly int _port;

        public PlcDiagnostics Diagnostics { get; } = new();

        public ModbusPlcClient(string ip, int port = 502)
        {
            _ip = ip;
            _port = port;
        }

        public async Task<bool> ConnectAsync()
        {
            try
            {
                _tcp = new TcpClient { ReceiveTimeout = 3000, SendTimeout = 3000 };
                await _tcp.ConnectAsync(_ip, _port);
                _master = ModbusIpMaster.CreateIp(_tcp);

                Diagnostics.IsConnected = true;
                Diagnostics.LastSuccess = DateTime.UtcNow;
                Diagnostics.ConsecutiveFailures = 0;
                return true;
            }
            catch (Exception ex)
            {
                Diagnostics.IsConnected = false;
                Diagnostics.LastFailure = DateTime.UtcNow;
                Diagnostics.LastError = ex.Message;
                Diagnostics.ConsecutiveFailures++;
                return false;
            }
        }

        public async Task<string> ReadAsync(string address, string dataType)
        {
            ushort reg = ModbusHelpers.Normalize(address);
            ushort raw = await Task.Run(() => _master!.ReadHoldingRegisters(1, reg, 1)[0]);
            return raw.ToString();
        }

        public async Task<Dictionary<int, string>> BatchReadAsync(ModbusRegisterMap map)
        {
            ushort[] data = await Task.Run(() =>
                map.RegisterType == "INPUT"
                    ? _master!.ReadInputRegisters(map.SlaveId, map.StartAddress, map.Count)
                    : _master!.ReadHoldingRegisters(map.SlaveId, map.StartAddress, map.Count));

            var result = new Dictionary<int, string>();

            foreach (var tag in map.Tags)
            {
                int index = ModbusHelpers.Normalize(tag.Address) - map.StartAddress;
                ushort raw = data[index];

                result[tag.TagId] = tag.DataType switch
                {
                    "BOOL" => ModbusHelpers.ReadBit(raw, 0).ToString(),
                    "REAL" => (raw * tag.ScaleFactor + tag.Offset).ToString("0.###"),
                    _ => raw.ToString()
                };
            }

            Diagnostics.LastSuccess = DateTime.UtcNow;
            return result;
        }

        public void Dispose()
        {
            _tcp?.Close();
        }
    }
}