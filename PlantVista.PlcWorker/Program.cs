using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PlantVista.PlcWorker;
using PlantVista.PlcWorker.Data;

var builder = Host.CreateDefaultBuilder(args);

if (OperatingSystem.IsWindows())
{
    builder.UseWindowsService();
}

builder.ConfigureServices((context, services) =>
{
    services.AddDbContext<PlantVistaDbContext>(options =>
        options.UseSqlServer(
            context.Configuration.GetConnectionString("PlantVistaDb")));

    services.AddHostedService<Worker>();
});

await builder.Build().RunAsync();
