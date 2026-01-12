using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlantVista.API.Data;
using PlantVista.API.Models;
using System.Data;

namespace PlantVista.API.Services
{
    public class ReportService
    {
        private readonly PlantVistaDbContext _context;
        private readonly IConfiguration _config;
        private readonly IMemoryCache _cache; // 🆕 Add caching

        //public ReportService(PlantVistaDbContext context, IConfiguration config)
        //{
        //    _context = context;
        //    _config = config;
        //}
        public ReportService(
            PlantVistaDbContext context,
            IConfiguration config,
            IMemoryCache cache) // 🆕 Inject cache
        {
            _context = context;
            _config = config;
            _cache = cache;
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
        // 🆕 NEW: Get report with all related data for designer
        public async Task<ReportMaster?> GetReportWithDetailsAsync(int reportId)
        {
            return await _context.ReportMasters
                .Include(r => r.DataSources)
                .Include(r => r.Columns)
                .Include(r => r.Joins)
                .Include(r => r.Filters)
                .Include(r => r.Visualizations)
                .Include(r => r.IntervalConfigs)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);
        }

        // 🆕 NEW: Preview report with sample data
        public async Task<List<Dictionary<string, object>>> PreviewReportAsync(
            int reportId, int limit = 100)
        {
            // Execute report but limit results for preview
            var now = DateTime.Now;
            var yesterday = now.AddDays(-1);

            var results = await ExecuteReportIntervalAsync(
                reportId, yesterday, now, 60);

            return results.Take(limit).ToList();
        }
        public async Task<List<Dictionary<string, object>>> ExecuteReportAsync(
            int reportId, DateTime start, DateTime end, int intervalMinutes = 60)
        {
            // Get report with data sources
            var report = await _context.ReportMasters
                .Include(r => r.DataSources)
                    .ThenInclude(ds => ds.Connection)
                .Include(r => r.Columns)
                .Include(r => r.Joins)
                .Include(r => r.Filters)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);

            if (report == null)
                throw new Exception("Report not found");

            // Get the primary data source connection
            var primaryDataSource = report.DataSources.FirstOrDefault();
            if (primaryDataSource?.Connection == null)
                throw new Exception("No data source configured");

            // Build connection string for the data source connection
            var connectionService = new ConnectionService(_context, _config);
            var connString = connectionService.BuildConnectionString(primaryDataSource.Connection);

            // Execute using the data source's connection
            var results = new List<Dictionary<string, object>>();

            await using var conn = new SqlConnection(connString);
            await conn.OpenAsync();

            // Use stored procedure or build dynamic query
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
        // 🆕 NEW: Save report configuration
        public async Task<int> SaveReportAsync(ReportMaster report)
        {
            if (report.ReportId == 0)
            {
                _context.ReportMasters.Add(report);
            }
            else
            {
                _context.ReportMasters.Update(report);
            }

            await _context.SaveChangesAsync();
            return report.ReportId;
        }
    }
}