using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PlantVista.API.Data;
using PlantVista.API.Helpers;
using PlantVista.API.Models;

namespace PlantVista.API.Services
{
    public class LicenseService
    {
        private readonly PlantVistaDbContext _context;
        private readonly ILogger<LicenseService> _logger;
        private readonly IConfiguration _config;
        private string _cachedLicenseJson = "";

        public LicenseService(PlantVistaDbContext context, ILogger<LicenseService> logger, IConfiguration config)
        {
            _context = context;
            _logger = logger;
            _config = config;
        }

        public async Task<bool> IsLicenseValidAsync()
        {
            var settings = await _context.ProjectSettings.FirstOrDefaultAsync();
            if (settings == null || string.IsNullOrWhiteSpace(settings.LicenseKey))
                return false;

            string publicKey = _config["License:PublicKeyPem"] ?? "";
            string licenseJson = settings.LicenseKey.Trim();

            if (!RsaLicenseHelper.VerifyLicense(publicKey, licenseJson))
                return false;

            if (RsaLicenseHelper.IsExpired(licenseJson))
                return false;

            _cachedLicenseJson = licenseJson;
            return true;
        }

        public async Task<ProjectSetting?> GetSettingsAsync() =>
            await _context.ProjectSettings.FirstOrDefaultAsync();

        public async Task<ProjectSetting> UpdateSettingsAsync(ProjectSetting model)
        {
            var existing = await _context.ProjectSettings.FirstOrDefaultAsync();
            if (existing == null)
                _context.ProjectSettings.Add(model);
            else
            {
                existing.ClientName = model.ClientName;
                existing.ProjectName = model.ProjectName;
                existing.Theme = model.Theme;
                existing.LogoPath = model.LogoPath;
                existing.LicenseKey = model.LicenseKey;
            }

            await _context.SaveChangesAsync();
            return model;
        }
    }
}