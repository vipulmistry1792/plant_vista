using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers.Legacy
{
    [ApiController]
    [Route("api/legacy/[controller]")]
    [Authorize]
    public class GraphicalReportController : ControllerBase
    {
        private readonly GraphicalReportService _service;

        public GraphicalReportController(GraphicalReportService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all graphical report configurations
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Get graphical report configurations by Report ID
        /// </summary>
        [HttpGet("{rptId:int}")]
        public async Task<IActionResult> GetByReportId(int rptId)
        {
            var result = await _service.GetByReportIdAsync(rptId);
            return Ok(result);
        }
    }
}
