using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models.Legacy;

namespace PlantVista.API.Services
{
    public class ContactService
    {
        private readonly PlantVistaDbContext _context;
        public ContactService(PlantVistaDbContext context) => _context = context;

        public async Task<IEnumerable<ContactMaster>> GetAllAsync() =>
            await _context.ContactMasters.AsNoTracking().ToListAsync();

        public async Task<ContactMaster?> GetByIdAsync(int id) =>
            await _context.ContactMasters.FindAsync(id);
    }
}