//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using PlantVista.API.Middleware;
//using PlantVista.API.Models;
//using PlantVista.API.Services;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//// Configure JWT
//builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
//var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
//var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);
//builder.Services.AddScoped<DatabaseSeeder>();
//builder.Services.AddScoped<LicenseService>();
//builder.Services.AddScoped<AutoExportLogService>();
//builder.Services.AddScoped<GraphicalReportService>();
//builder.Services.AddScoped<ContactService>();
//builder.Services.AddScoped<ReportConfigService>();
//builder.Services.AddScoped<ReportConnectionService>();
//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})

//.AddJwtBearer(options =>
//{
//    options.RequireHttpsMetadata = true;
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        ValidIssuer = jwtSettings.Issuer,
//        ValidAudience = jwtSettings.Audience,
//        IssuerSigningKey = new SymmetricSecurityKey(key)
//    };
//});

//// Dependency injection
//builder.Services.AddScoped<UserService>();
//builder.Services.AddScoped<JwtTokenService>();

//// Add MVC & DbContext as usual
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();
//// Enforce license before controllers
//app.UseLicenseValidation();
//app.UseAuthentication();
//app.UseAuthorization();
//app.MapControllers();
//using (var scope = app.Services.CreateScope())
//{
//    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
//    await seeder.SeedAsync();
//}
//app.Run();
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlantVista.API.Data;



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
        builder.Configuration.GetConnectionString("PlantVistaDb"), // ✅ match JSON key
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
// DEPENDENCY INJECTION
// =============================
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddScoped<LicenseService>();
builder.Services.AddScoped<AutoExportLogService>();
builder.Services.AddScoped<GraphicalReportService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddScoped<ReportConfigService>();
builder.Services.AddScoped<ReportConnectionService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<JwtTokenService>();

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

// ---------- LICENSE VALIDATION ----------
if (!app.Environment.IsDevelopment())
{
    app.UseLicenseValidation(); // only enforce in staging/production
}

// ---------- PIPELINE ----------
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// ---------- SEED DATABASE ----------
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

// ---------- RUN ----------
app.Run();
