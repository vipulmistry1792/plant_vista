using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;
using System.Threading.Tasks;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        // Add methods here
    }
}