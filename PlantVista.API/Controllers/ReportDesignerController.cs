// PlantVista.API/Controllers/ReportDesignerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.DTOs;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers;

/// <summary>
/// Report Designer API - Handles no-code report creation, execution, and management
/// </summary>
[ApiController]
[Route("api/report-designer")]
[Authorize]
public class ReportDesignerController : ControllerBase
{
    private readonly ReportDesignerService _reportDesignerService;
    private readonly ILogger<ReportDesignerController> _logger;

    public ReportDesignerController(
        ReportDesignerService reportDesignerService,
        ILogger<ReportDesignerController> logger)
    {
        _reportDesignerService = reportDesignerService;
        _logger = logger;
    }

    // ==================== REPORT CRUD ====================

    /// <summary>
    /// Get all reports (for report list page)
    /// </summary>
    /// <returns>List of all active reports</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ReportListItemResponse>), 200)]
    public async Task<IActionResult> GetAllReports()
    {
        try
        {
            var reports = await _reportDesignerService.GetAllReportsAsync();
            return Ok(reports);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all reports");
            return StatusCode(500, new { error = "Failed to retrieve reports" });
        }
    }

    /// <summary>
    /// Get a specific report definition (for editing)
    /// </summary>
    /// <param name="id">Report ID</param>
    /// <returns>Complete report definition including data sources, joins, columns, filters, visualizations</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReportDefinitionResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetReport(int id)
    {
        try
        {
            var report = await _reportDesignerService.GetReportAsync(id);
            
            if (report == null)
                return NotFound(new { error = "Report not found" });
            
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report {ReportId}", id);
            return StatusCode(500, new { error = "Failed to retrieve report" });
        }
    }

    /// <summary>
    /// Save or update a report definition
    /// </summary>
    /// <param name="request">Complete report definition</param>
    /// <returns>Saved report ID</returns>
    [HttpPost("save")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> SaveReport([FromBody] SaveReportRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var (success, reportId, message) = await _reportDesignerService.SaveReportAsync(request);
            
            if (!success)
                return BadRequest(new { error = message });
            
            return Ok(new 
            { 
                success = true,
                reportId, 
                message,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving report");
            return StatusCode(500, new { error = $"Failed to save report: {ex.Message}" });
        }
    }

    /// <summary>
    /// Delete a report (soft delete)
    /// </summary>
    /// <param name="id">Report ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteReport(int id)
    {
        try
        {
            var (success, message) = await _reportDesignerService.DeleteReportAsync(id);
            
            if (!success)
                return NotFound(new { error = message });
            
            return Ok(new { success = true, message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting report {ReportId}", id);
            return StatusCode(500, new { error = "Failed to delete report" });
        }
    }

    // ==================== REPORT EXECUTION ====================

    /// <summary>
    /// Preview a report without saving (for designer real-time preview)
    /// </summary>
    /// <param name="request">Report definition and parameters</param>
    /// <returns>First 100 rows of results</returns>
    [HttpPost("preview")]
    [ProducesResponseType(typeof(ReportExecutionResult), 200)]
    public async Task<IActionResult> PreviewReport([FromBody] PreviewReportRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _reportDesignerService.PreviewReportAsync(request);
            
            if (!result.Success)
                return BadRequest(result);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error previewing report");
            return StatusCode(500, new 
            { 
                success = false,
                message = $"Preview failed: {ex.Message}" 
            });
        }
    }

    /// <summary>
    /// Execute a saved report with runtime parameters
    /// </summary>
    /// <param name="id">Report ID</param>
    /// <param name="request">Runtime parameters (for filters marked as parameters)</param>
    /// <returns>Report execution results with data</returns>
    [HttpPost("execute/{id}")]
    [ProducesResponseType(typeof(ReportExecutionResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ExecuteReport(
        int id, 
        [FromBody] ExecuteReportRequest request)
    {
        try
        {
            var result = await _reportDesignerService.ExecuteReportAsync(
                id, 
                request.Parameters ?? new(),
                request.RowLimit
            );
            
            if (!result.Success)
            {
                if (result.Message?.Contains("not found") == true)
                    return NotFound(result);
                
                return BadRequest(result);
            }
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing report {ReportId}", id);
            return StatusCode(500, new 
            { 
                success = false,
                message = $"Execution failed: {ex.Message}" 
            });
        }
    }

    // ==================== VERSION MANAGEMENT ====================

    /// <summary>
    /// Get all versions of a report
    /// </summary>
    /// <param name="id">Report ID</param>
    /// <returns>List of report versions</returns>
    [HttpGet("{id}/versions")]
    [ProducesResponseType(typeof(List<ReportVersionResponse>), 200)]
    public async Task<IActionResult> GetVersions(int id)
    {
        try
        {
            var versions = await _reportDesignerService.GetVersionsAsync(id);
            return Ok(versions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting versions for report {ReportId}", id);
            return StatusCode(500, new { error = "Failed to retrieve versions" });
        }
    }

    /// <summary>
    /// Rollback to a previous version
    /// </summary>
    /// <param name="versionId">Version ID to rollback to</param>
    /// <returns>Success status</returns>
    [HttpPost("version/{versionId}/rollback")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RollbackVersion(int versionId)
    {
        try
        {
            var (success, message) = await _reportDesignerService.RollbackToVersionAsync(versionId);
            
            if (!success)
                return NotFound(new { error = message });
            
            return Ok(new 
            { 
                success = true, 
                message,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rolling back version {VersionId}", versionId);
            return StatusCode(500, new { error = "Failed to rollback version" });
        }
    }

    // ==================== UTILITY ENDPOINTS ====================

    /// <summary>
    /// Validate SQL syntax without executing (future enhancement)
    /// </summary>
    /// <param name="request">Report definition</param>
    /// <returns>Validation result</returns>
    [HttpPost("validate")]
    [ProducesResponseType(200)]
    public IActionResult ValidateReport([FromBody] PreviewReportRequest request)
    {
        // TODO: Implement SQL validation logic
        return Ok(new 
        { 
            valid = true, 
            message = "Report structure is valid",
            warnings = new List<string>()
        });
    }

    /// <summary>
    /// Get report execution statistics (for dashboard widgets)
    /// </summary>
    /// <param name="id">Report ID</param>
    /// <returns>Execution stats</returns>
    [HttpGet("{id}/stats")]
    [ProducesResponseType(200)]
    public IActionResult GetReportStats(int id)
    {
        // TODO: Implement execution statistics tracking
        return Ok(new 
        { 
            reportId = id,
            totalExecutions = 0,
            avgExecutionTime = 0.0,
            lastExecuted = (DateTime?)null
        });
    }

    /// <summary>
    /// Clone/duplicate an existing report
    /// </summary>
    /// <param name="id">Report ID to clone</param>
    /// <returns>New report ID</returns>
    [HttpPost("{id}/clone")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CloneReport(int id)
    {
        try
        {
            var originalReport = await _reportDesignerService.GetReportAsync(id);
            
            if (originalReport == null)
                return NotFound(new { error = "Report not found" });
            
            var cloneRequest = new SaveReportRequest
            {
                ReportId = null, // Force new report
                ReportName = $"{originalReport.ReportName} (Copy)",
                ReportType = originalReport.ReportType,
                Description = originalReport.Description,
                DateTimeColumn = originalReport.DateTimeColumn,
                IsActive = true,
                DataSources = originalReport.DataSources,
                Joins = originalReport.Joins,
                Columns = originalReport.Columns,
                Filters = originalReport.Filters,
                Visualizations = originalReport.Visualizations,
                LayoutJson = originalReport.LayoutJson,
                ChangeDescription = $"Cloned from Report ID {id}"
            };
            
            var (success, reportId, message) = await _reportDesignerService.SaveReportAsync(cloneRequest);
            
            if (!success)
                return BadRequest(new { error = message });
            
            return Ok(new 
            { 
                success = true,
                reportId,
                message = "Report cloned successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cloning report {ReportId}", id);
            return StatusCode(500, new { error = "Failed to clone report" });
        }
    }
}
