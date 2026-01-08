using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.DTOs;
using PlantVista.API.Data;
using PlantVista.API.Models;
namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc/alarms")]
    public class PlcAlarmsController : ControllerBase
    {
        private readonly PlantVistaDbContext _db;

        public PlcAlarmsController(PlantVistaDbContext db)
        {
            _db = db;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var alarms = await _db.PlcAlarms
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.RaisedAt)
                .Select(a => new PlcAlarmDto
                {
                    AlarmId = a.AlarmId,
                    AlarmType = a.AlarmType,
                    Severity = a.Severity,
                    Message = a.Message,
                    IsActive = a.IsActive,
                    RaisedAt = a.RaisedAt
                })
                .ToListAsync();

            return Ok(alarms);
        }
    }
}
