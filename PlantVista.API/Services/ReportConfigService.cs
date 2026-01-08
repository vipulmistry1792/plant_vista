using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models.Legacy;

namespace PlantVista.API.Services
{
    public class ReportConfigService
    {
        private readonly PlantVistaDbContext _context;
        public ReportConfigService(PlantVistaDbContext context) => _context = context;

        public async Task<IEnumerable<ReportConfig>> GetAllAsync() =>
            await _context.ReportConfigs.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<ReportConfig>> GetByReportIdAsync(int rptId) =>
            await _context.ReportConfigs
                .Where(r => r.RptId == rptId)
                .AsNoTracking()
                .ToListAsync();
    }
}
