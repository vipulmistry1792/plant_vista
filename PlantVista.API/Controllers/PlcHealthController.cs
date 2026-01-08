using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;
namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc/health")]
    public class PlcHealthController : ControllerBase
    {
        private readonly PlantVistaDbContext _db;

        public PlcHealthController(PlantVistaDbContext db)
        {
            _db = db;
        }

        [HttpGet("{plcId}")]
        public async Task<IActionResult> GetHealth(int plcId)
        {
            var health = await _db.PlcHealthLogs
                .Where(h => h.PlcId == plcId)
                .OrderByDescending(h => h.LoggedAt)
                .FirstOrDefaultAsync();

            return Ok(health);
        }
    }
}
