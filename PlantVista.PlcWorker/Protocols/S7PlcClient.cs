using S7.Net;

namespace PlantVista.PlcWorker.Protocols
{
    public class S7PlcClient : IPlcClient
    {
        private readonly Plc _plc;
        public PlcDiagnostics Diagnostics { get; } = new();

        public S7PlcClient(string ip, int rack, int slot, string cpuType)
        {
            _plc = new Plc(
                cpuType switch
                {
                    "S7300" => CpuType.S7300,
                    "S7400" => CpuType.S7400,
                    "S71200" => CpuType.S71200,
                    "S71500" => CpuType.S71500,
                    _ => CpuType.S71500
                },
                ip,
                (short)rack,
                (short)slot
            );
        }

        public async Task<bool> ConnectAsync()
        {
            try
            {
                await Task.Run(() => _plc.Open());
                Diagnostics.IsConnected = _plc.IsConnected;
                Diagnostics.LastSuccess = DateTime.UtcNow;
                return _plc.IsConnected;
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
            var value = await Task.Run(() => _plc.Read(address));
            return value?.ToString() ?? "0";
        }

        public void Dispose()
        {
            if (_plc.IsConnected)
                _plc.Close();
        }
    }
}