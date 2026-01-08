using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Services
{
    public class MenuService
    {
        private readonly PlantVistaDbContext _context;

        public MenuService(PlantVistaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Menu>> GetMenuTreeForUserAsync(int userId)
        {
            var allowedKeys = await _context.UserPermissions
                .Where(p => p.UserId == userId && p.CanView)
                .Select(p => p.MenuKey)
                .ToListAsync();

            var allMenus = await _context.Menus
                .Include(m => m.ChildMenus)
                .AsNoTracking()
                .ToListAsync();

            var filtered = allMenus
                .Where(m => allowedKeys.Contains(m.MenuId.ToString()) || m.Level == 1)
                .ToList();

            return filtered;
        }
    }
}