using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc-tags")]
    public class PlcTagsController : ControllerBase
    {
        private readonly PlantVistaDbContext _db;

        public PlcTagsController(PlantVistaDbContext db)
        {
            _db = db;
        }

        // GET: api/plc-tags/plc/{plcId}
        [HttpGet("plc/{plcId}")]
        public async Task<IActionResult> GetByPlc(int plcId)
        {
            var tags = await _db.PlcTags
                .Where(t => t.PlcId == plcId)
                .ToListAsync();

            return Ok(tags);
        }

        // POST: api/plc-tags
        [HttpPost]
        public async Task<IActionResult> Create(PlcTag tag)
        {
            _db.PlcTags.Add(tag);
            await _db.SaveChangesAsync();
            return Ok(tag);
        }

        // PUT: api/plc-tags/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PlcTag tag)
        {
            if (id != tag.TagId)
                return BadRequest("TagId mismatch");

            _db.PlcTags.Update(tag);
            await _db.SaveChangesAsync();
            return Ok(tag);
        }

        // DELETE: api/plc-tags/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _db.PlcTags.FindAsync(id);
            if (tag == null)
                return NotFound();

            _db.PlcTags.Remove(tag);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
