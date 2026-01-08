using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models.Legacy;

namespace PlantVista.API.Services
{
    public class ReportConnectionService
    {
        private readonly PlantVistaDbContext _context;
        public ReportConnectionService(PlantVistaDbContext context) => _context = context;

        public async Task<IEnumerable<ReportConnection>> GetAllAsync() =>
            await _context.ReportConnections.AsNoTracking().ToListAsync();
    }
}
