//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using PlantVista.API.Models;
//using PlantVista.API.Services;

//namespace PlantVista.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    [Authorize] // license management is secured
//    public class LicenseController : ControllerBase
//    {
//        private readonly LicenseService _licenseService;

//        public LicenseController(LicenseService licenseService)
//        {
//            _licenseService = licenseService;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetLicense()
//        {
//            var settings = await _licenseService.GetProjectSettingsAsync();
//            if (settings == null)
//                return NotFound(new { message = "Project settings not found." });

//            return Ok(settings);
//        }

//        [HttpPost("update")]
//        public async Task<IActionResult> Update([FromBody] ProjectSetting model)
//        {
//            var updated = await _licenseService.UpdateProjectSettingsAsync(model);
//            return Ok(updated);
//        }

//        [AllowAnonymous]
//        [HttpPost("validate")]
//        public IActionResult Validate([FromBody] LicenseValidateRequest request)
//        {
//            bool valid = _licenseService.ValidateLicense(request.LicenseKey);
//            return Ok(new { isValid = valid });
//        }
//    }

//    public class LicenseValidateRequest
//    {
//        public string LicenseKey { get; set; } = string.Empty;
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Models;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // License management requires authentication
    public class LicenseController : ControllerBase
    {
        private readonly LicenseService _licenseService;

        public LicenseController(LicenseService licenseService)
        {
            _licenseService = licenseService;
        }

        /// <summary>
        /// Returns the current project / license settings record.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetLicense()
        {
            var settings = await _licenseService.GetSettingsAsync();
            if (settings == null)
                return NotFound(new { message = "Project settings not found." });

            return Ok(settings);
        }

        /// <summary>
        /// Updates project metadata and license JSON.
        /// </summary>
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] ProjectSetting model)
        {
            var updated = await _licenseService.UpdateSettingsAsync(model);
            return Ok(updated);
        }

        /// <summary>
        /// Validates the currently stored license in the database.
        /// This endpoint is anonymous so it can be called at startup or from license setup screens.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("validate")]
        public async Task<IActionResult> Validate()
        {
            bool valid = await _licenseService.IsLicenseValidAsync();
            return Ok(new { isValid = valid });
        }
    }
}
