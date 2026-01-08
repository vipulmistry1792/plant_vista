using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models.Legacy;

namespace PlantVista.API.Services
{
    public class AutoExportLogService
    {
        private readonly PlantVistaDbContext _context;
        public AutoExportLogService(PlantVistaDbContext context) => _context = context;

        public async Task<IEnumerable<AutoExportLogMaster>> GetAllAsync() =>
            await _context.AutoExportLogMasters.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<AutoExportLogMaster>> GetByReportIdAsync(int rptId) =>
            await _context.AutoExportLogMasters
                .Where(x => x.RptId == rptId)
                .AsNoTracking()
                .OrderByDescending(x => x.LogTime)
                .ToListAsync();
    }
}