using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models.Legacy;

namespace PlantVista.API.Services
{
    public class GraphicalReportService
    {
        private readonly PlantVistaDbContext _context;
        public GraphicalReportService(PlantVistaDbContext context) => _context = context;

        public async Task<IEnumerable<GraphicalReportMaster>> GetAllAsync() =>
            await _context.GraphicalReportMasters.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<GraphicalReportMaster>> GetByReportIdAsync(int rptId) =>
            await _context.GraphicalReportMasters
                .Where(r => r.RptId == rptId)
                .AsNoTracking()
                .ToListAsync();
    }
}