using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PlantVista.PlcWorker.Data;
using PlantVista.PlcWorker.Models;
using PlantVista.PlcWorker.Protocols;

namespace PlantVista.PlcWorker
{
    public class Worker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<Worker> _logger;

        public Worker(
            IServiceScopeFactory scopeFactory,
            ILogger<Worker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PlantVistaDbContext>();

                var tags = await db.PlcTags
                    .Include(t => t.PlcConnection)
                    .Where(t => t.IsLoggingEnabled)
                    .ToListAsync(stoppingToken);

                foreach (var group in tags.GroupBy(t => t.PlcConnection!))
                {
                    using var client = PlcClientFactory.Create(group.Key);

                    if (!await client.ConnectAsync())
                        continue;

                    if (client is ModbusPlcClient modbus)
                    {
                        var maps = ModbusRegisterMapBuilder.Build(group);
                        foreach (var map in maps)
                        {
                            var values = await modbus.BatchReadAsync(map);
                            foreach (var kv in values)
                                db.PlcTagLogs.Add(new PlcTagLog
                                {
                                    TagId = kv.Key,
                                    TagValue = kv.Value,
                                    LoggedAt = DateTime.UtcNow,
                                    Quality = "GOOD"
                                });
                        }
                    }
                    else
                    {
                        foreach (var tag in group)
                        {
                            var value = await client.ReadAsync(tag.Address, tag.DataType);
                            db.PlcTagLogs.Add(new PlcTagLog
                            {
                                TagId = tag.TagId,
                                TagValue = value,
                                LoggedAt = DateTime.UtcNow,
                                Quality = "GOOD"
                            });
                        }
                    }

                    db.PlcHealthLogs.Add(new PlcHealthLog
                    {
                        PlcId = group.Key.PlcId,
                        IsConnected = client.Diagnostics.IsConnected,
                        LastSuccess = client.Diagnostics.LastSuccess,
                        LastFailure = client.Diagnostics.LastFailure,
                        ConsecutiveFailures = client.Diagnostics.ConsecutiveFailures,
                        LastError = client.Diagnostics.LastError
                    });
                }

                await db.SaveChangesAsync(stoppingToken);
                await Task.Delay(1000, stoppingToken);
            }
        }

        private string SimulateRead(PlcTag tag)
        {
            return tag.DataType switch
            {
                "REAL" => Random.Shared.Next(1000, 2000).ToString(),
                "INT" => Random.Shared.Next(0, 100).ToString(),
                "BOOL" => (Random.Shared.Next(0, 2) == 1).ToString(),
                _ => "0"
            };
        }
    }
}
