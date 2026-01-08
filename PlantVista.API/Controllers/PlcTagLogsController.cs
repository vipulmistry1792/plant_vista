using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc-tag-logs")]
    public class PlcTagLogsController : ControllerBase
    {
        private readonly PlantVistaDbContext _db;

        public PlcTagLogsController(PlantVistaDbContext db)
        {
            _db = db;
        }

        // POST: api/plc-tag-logs
        [HttpPost]
        public async Task<IActionResult> Insert(PlcTagLog log)
        {
            log.LoggedAt = DateTime.UtcNow;

            _db.PlcTagLogs.Add(log);
            await _db.SaveChangesAsync();

            return Ok();
        }

        // GET: api/plc-tag-logs/{tagId}
        [HttpGet("{tagId}")]
        public async Task<IActionResult> GetHistory(
            int tagId,
            DateTime from,
            DateTime to)
        {
            var data = await _db.PlcTagLogs
                .Where(x => x.TagId == tagId &&
                            x.LoggedAt >= from &&
                            x.LoggedAt <= to)
                .OrderBy(x => x.LoggedAt)
                .ToListAsync();

            return Ok(data);
        }
    }
}
