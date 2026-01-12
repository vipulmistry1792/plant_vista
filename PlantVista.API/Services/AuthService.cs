// PlantVista.API/Services/AuthService.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlantVista.API.Data;
using PlantVista.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlantVista.API.Services;

public class AuthService
{
    private readonly PlantVistaDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(PlantVistaDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<(bool Success, string Token, User? User)> LoginAsync(
        string username, string password)
    {
        // Find user with role
        var user = await _context.Users
            .Include(u => u.Role)
            .Include(u => u.Permissions)
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

        if (user == null)
            return (false, string.Empty, null);

        // Verify password (implement proper hashing)
        if (!VerifyPassword(password, user.PasswordHash))
            return (false, string.Empty, null);

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Generate JWT token with role and permissions
        var token = GenerateJwtToken(user);

        return (true, token, user);
    }

    private string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"] ?? throw new Exception("JWT Key missing")));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // Get user permissions
        var permissions = user.Permissions
            .Select(p => p.MenuKey)
            .ToList();

        // Add role permissions
        if (user.Role?.PermissionsJson != null)
        {
            var rolePermissions = JsonSerializer.Deserialize<List<string>>(user.Role.PermissionsJson) ?? new List<string>();
            permissions.AddRange(rolePermissions);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Viewer"),
            new Claim("RoleId", user.RoleId.ToString()),
            new Claim("Permissions", JsonSerializer.Serialize(permissions))
        };

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private bool VerifyPassword(string password, string hash)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var computedHash = sha.ComputeHash(bytes);
        var computedHashString = Convert.ToBase64String(computedHash);
        return computedHashString == hash;
    }
}