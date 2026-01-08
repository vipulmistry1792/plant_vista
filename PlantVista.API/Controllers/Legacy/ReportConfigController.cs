using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers.Legacy
{
    [ApiController]
    [Route("api/legacy/[controller]")]
    [Authorize]
    public class ReportConfigController : ControllerBase
    {
        private readonly ReportConfigService _service;
        public ReportConfigController(ReportConfigService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [HttpGet("{rptId}")]
        public async Task<IActionResult> GetByReportId(int rptId) =>
            Ok(await _service.GetByReportIdAsync(rptId));
    }
}
