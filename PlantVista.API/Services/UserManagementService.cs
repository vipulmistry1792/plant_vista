using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Services
{
    public class UserManagementService
    {
        private readonly PlantVistaDbContext _context;

        public UserManagementService(PlantVistaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync() =>
            await _context.Users.AsNoTracking().ToListAsync();

        public async Task<User?> GetByIdAsync(int id) =>
            await _context.Users
                .Include(u => u.Permissions)
                .FirstOrDefaultAsync(u => u.UserId == id);

        public async Task<User?> UpdateStatusAsync(int id, bool isActive)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            user.IsActive = isActive;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<UserPermission>> GetUserPermissionsAsync(int userId) =>
            await _context.UserPermissions
                .Where(p => p.UserId == userId)
                .AsNoTracking()
                .ToListAsync();

        public async Task UpdateUserPermissionsAsync(int userId, IEnumerable<UserPermission> permissions)
        {
            var existing = _context.UserPermissions.Where(p => p.UserId == userId);
            _context.UserPermissions.RemoveRange(existing);
            await _context.SaveChangesAsync();

            foreach (var p in permissions)
                p.UserId = userId;

            _context.UserPermissions.AddRange(permissions);
            await _context.SaveChangesAsync();
        }
    }
}