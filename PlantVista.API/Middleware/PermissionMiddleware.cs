// PlantVista.API/Middleware/PermissionMiddleware.cs
using System.Text.Json;

namespace PlantVista.API.Middleware;

public class PermissionMiddleware
{
    private readonly RequestDelegate _next;

    public PermissionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Add helper methods to check permissions
        context.Items["HasPermission"] = (string permission) =>
        {
            var permissionsClaim = context.User.Claims
                .FirstOrDefault(c => c.Type == "Permissions");

            if (permissionsClaim == null)
                return false;

            var permissions = JsonSerializer.Deserialize<List<string>>(permissionsClaim.Value)
                ?? new List<string>();

            return permissions.Contains("*") ||
                   permissions.Contains(permission) ||
                   permissions.Any(p => p.EndsWith(":*") && permission.StartsWith(p.Split(':')[0]));
        };

        await _next(context);
    }
}

// Extension method
public static class PermissionMiddlewareExtensions
{
    public static IApplicationBuilder UsePermissionMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<PermissionMiddleware>();
    }
}