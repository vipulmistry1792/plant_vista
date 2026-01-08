using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers.Legacy
{
    [ApiController]
    [Route("api/legacy/[controller]")]
    [Authorize]
    public class AutoExportLogController : ControllerBase
    {
        private readonly AutoExportLogService _service;

        public AutoExportLogController(AutoExportLogService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all auto-export log records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Get auto-export logs for a specific report ID
        /// </summary>
        [HttpGet("{rptId:int}")]
        public async Task<IActionResult> GetByReportId(int rptId)
        {
            var result = await _service.GetByReportIdAsync(rptId);
            return Ok(result);
        }
    }
}