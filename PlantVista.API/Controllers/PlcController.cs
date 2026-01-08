using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc")]
    public class PlcController : ControllerBase
    {
        private readonly PlantVistaDbContext _db;

        public PlcController(PlantVistaDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plcs = await _db.PlcConnections
                                .Where(p => p.IsActive)
                                .ToListAsync();
            return Ok(plcs);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PlcConnection plc)
        {
            _db.PlcConnections.Add(plc);
            await _db.SaveChangesAsync();
            return Ok(plc);
        }
    }
}
