using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReports() =>
            Ok(await _reportService.GetReportsAsync());

        [HttpGet("{reportId}/execute")]
        public async Task<IActionResult> Execute(
            int reportId, [FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int interval = 60)
        {
            var data = await _reportService.ExecuteReportIntervalAsync(reportId, start, end, interval);
            return Ok(data);
        }
    }
}