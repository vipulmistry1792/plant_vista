using PlantVista.API.Services;

namespace PlantVista.API.Middleware
{
    public class LicenseMiddleware
    {
        private readonly RequestDelegate _next;

        public LicenseMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, LicenseService licenseService)
        {
            var path = context.Request.Path.Value?.ToLower();

            if (path != null && !path.StartsWith("/api/license"))
            {
                var valid = await licenseService.IsLicenseValidAsync();
                if (!valid)
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "License invalid or expired",
                        code = "LICENSE_INVALID"
                    });
                    return;
                }
            }

            await _next(context);
        }
    }

    public static class LicenseMiddlewareExtensions
    {
        public static IApplicationBuilder UseLicenseValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LicenseMiddleware>();
        }
    }
}
