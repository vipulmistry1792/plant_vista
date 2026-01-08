using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Services
{
    public class DatabaseSeeder
    {
        private readonly PlantVistaDbContext _context;

        public DatabaseSeeder(PlantVistaDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.MigrateAsync();

            // --- 1. Admin user ---
            if (!await _context.Users.AnyAsync())
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@plantvista.local",
                    PasswordHash = UserService.HashPassword("Admin@123"),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(admin);
                await _context.SaveChangesAsync();
            }

            var adminUser = await _context.Users.FirstAsync(u => u.Username == "admin");

            // --- 2. Default menus ---
            if (!await _context.Menus.AnyAsync())
            {
                var rootDashboard = new Menu { Name = "Dashboard", Level = 1 };
                var rootReports = new Menu { Name = "Reports", Level = 1 };
                var rootConfig = new Menu { Name = "Configuration", Level = 1 };

                var plcMenu = new Menu { Name = "PLC", Level = 0, ParentMenu = rootDashboard };
                var alarmsMenu = new Menu { Name = "Alarms", Level = 0, ParentMenu = rootDashboard };
                var settingsMenu = new Menu { Name = "Project Settings", Level = 0, ParentMenu = rootConfig };
                var usersMenu = new Menu { Name = "User Management", Level = 0, ParentMenu = rootConfig };

                _context.Menus.AddRange(rootDashboard, rootReports, rootConfig,
                                        plcMenu, alarmsMenu, settingsMenu, usersMenu);
                await _context.SaveChangesAsync();
            }

            var menus = await _context.Menus.ToListAsync();

            // --- 3. Permissions for admin ---
            if (!await _context.UserPermissions.AnyAsync())
            {
                var adminPerms = menus.Select(m => new UserPermission
                {
                    UserId = adminUser.UserId,
                    MenuKey = m.MenuId.ToString(),
                    CanView = true,
                    CanEdit = true
                }).ToList();

                _context.UserPermissions.AddRange(adminPerms);
                await _context.SaveChangesAsync();
            }
        }
    }
}
