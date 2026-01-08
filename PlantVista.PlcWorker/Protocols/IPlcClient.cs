using PlantVista.PlcWorker.Protocols;

namespace PlantVista.PlcWorker.Protocols
{
    public interface IPlcClient : IDisposable
    {
        Task<bool> ConnectAsync();
        Task<string> ReadAsync(string address, string dataType);

        PlcDiagnostics Diagnostics { get; }
    }
}