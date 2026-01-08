using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers.Legacy
{
    [ApiController]
    [Route("api/legacy/[controller]")]
    [Authorize]
    public class ReportConnectionController : ControllerBase
    {
        private readonly ReportConnectionService _service;

        public ReportConnectionController(ReportConnectionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all report connection definitions
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
    }
}