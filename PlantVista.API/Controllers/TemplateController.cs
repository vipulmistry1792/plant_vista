// PlantVista.API/Controllers/TemplateController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;

namespace PlantVista.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TemplateController : ControllerBase
{
    private readonly PlantVistaDbContext _context;

    public TemplateController(PlantVistaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTemplates()
    {
        var templates = await _context.ReportTemplates
            .Where(t => t.IsPublic)
            .ToListAsync();

        return Ok(templates);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTemplate(int id)
    {
        var template = await _context.ReportTemplates.FindAsync(id);
        if (template == null)
            return NotFound();

        return Ok(template);
    }

    [HttpPost("{templateId}/apply")]
    public async Task<IActionResult> ApplyTemplate(int templateId)
    {
        var template = await _context.ReportTemplates.FindAsync(templateId);
        if (template == null)
            return NotFound();

        // Create new report from template
        // TODO: Deserialize TemplateJson and create report

        return Ok(new { message = "Template applied successfully" });
    }
}