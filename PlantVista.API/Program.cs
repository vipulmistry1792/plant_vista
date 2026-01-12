using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlantVista.API.Data;
using PlantVista.API.Hubs;
using PlantVista.API.Middleware;
using PlantVista.API.Models;
using PlantVista.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =============================
// DATABASE CONTEXT
// =============================
builder.Services.AddDbContext<PlantVistaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PlantVistaDb"),
        sql => sql.MigrationsAssembly("PlantVista.API")
    ));

// =============================
// JWT CONFIGURATION
// =============================
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// =============================
// AUTHORIZATION POLICIES
// =============================
builder.Services.AddAuthorization(options =>
{
    // Role-based policies
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("PowerUserOrAdmin", policy =>
        policy.RequireRole("Admin", "PowerUser"));

    // Permission-based policies
    options.AddPolicy("ViewReports", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                c.Type == "Permissions" &&
                (c.Value.Contains("reports:view") || c.Value.Contains("*")))));

    options.AddPolicy("CreateReports", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                c.Type == "Permissions" &&
                (c.Value.Contains("reports:create") ||
                 c.Value.Contains("reports:*") ||
                 c.Value.Contains("*")))));

    options.AddPolicy("EditReports", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                c.Type == "Permissions" &&
                (c.Value.Contains("reports:edit") ||
                 c.Value.Contains("reports:*") ||
                 c.Value.Contains("*")))));

    options.AddPolicy("DeleteReports", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                c.Type == "Permissions" &&
                (c.Value.Contains("reports:delete") ||
                 c.Value.Contains("reports:*") ||
                 c.Value.Contains("*")))));

    options.AddPolicy("ManageUsers", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(c =>
                c.Type == "Permissions" &&
                (c.Value.Contains("users:edit") ||
                 c.Value.Contains("users:*") ||
                 c.Value.Contains("*")))));
});

// =============================
// DEPENDENCY INJECTION
// =============================
// Database seeder
builder.Services.AddScoped<DatabaseSeeder>();

// License service
builder.Services.AddScoped<LicenseService>();

// Legacy services
builder.Services.AddScoped<AutoExportLogService>();
builder.Services.AddScoped<GraphicalReportService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddScoped<ReportConfigService>();
builder.Services.AddScoped<ReportConnectionService>();

// User & Authentication services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserManagementService>();
builder.Services.AddScoped<AuthService>();

// No-code reporting services
builder.Services.AddScoped<ConnectionService>();
builder.Services.AddScoped<QueryBuilderService>();
builder.Services.AddScoped<ReportService>();

// Other services
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<PlcQueryService>();
builder.Services.AddScoped<AlarmQueryService>();

// Memory cache
builder.Services.AddMemoryCache();
builder.Services.AddSignalR();
// =============================
// CORS CONFIGURATION
// =============================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",      // React dev server
                "http://localhost:5173",      // Vite dev server
                "http://localhost:5174",      // Alternative port
                "http://localhost:4200")      // Angular (if needed)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// =============================
// MVC + SWAGGER
// =============================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =============================
// BUILD APPLICATION
// =============================
var app = builder.Build();

// =============================
// LICENSE VALIDATION
// =============================
if (!app.Environment.IsDevelopment())
{
    app.UseLicenseValidation();
}

// =============================
// MIDDLEWARE PIPELINE
// =============================
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.MapHub<DashboardHub>("/hubs/dashboard");
app.UseAuthorization();


// =============================
// DEVELOPMENT TOOLS
// =============================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// =============================
// MAP CONTROLLERS
// =============================
app.MapControllers();

// =============================
// SEED DATABASE
// =============================
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

// =============================
// RUN APPLICATION
// =============================
app.Run();
