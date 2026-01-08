using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;
using System.Data;

namespace PlantVista.API.Services
{
    public class ReportService
    {
        private readonly PlantVistaDbContext _context;
        private readonly IConfiguration _config;

        public ReportService(PlantVistaDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<List<Dictionary<string, object>>> ExecuteReportIntervalAsync(
            int reportId, DateTime start, DateTime end, int intervalMinutes)
        {
            var results = new List<Dictionary<string, object>>();

            var connString = _config.GetConnectionString("DefaultConnection");
            await using var conn = new SqlConnection(connString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_ExecuteReport_Interval", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@ReportId", reportId);
            cmd.Parameters.AddWithValue("@StartDT", start);
            cmd.Parameters.AddWithValue("@EndDT", end);
            cmd.Parameters.AddWithValue("@IntervalMinutes", intervalMinutes);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = Enumerable.Range(0, reader.FieldCount)
                    .ToDictionary(reader.GetName, reader.GetValue);
                results.Add(row);
            }

            return results;
        }

        public async Task<IEnumerable<ReportMaster>> GetReportsAsync() =>
            await _context.ReportMasters
                .Where(r => r.IsActive)
                .AsNoTracking()
                .ToListAsync();
    }
}