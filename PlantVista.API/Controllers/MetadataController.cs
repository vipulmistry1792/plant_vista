// PlantVista.API/Controllers/MetadataController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MetadataController : ControllerBase
{
    private readonly ConnectionService _connectionService;

    public MetadataController(ConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    // 1️⃣ Get all available connections
    [HttpGet("connections")]
    public async Task<IActionResult> GetConnections()
    {
        var connections = await _connectionService.GetConnectionsAsync();
        return Ok(connections.Select(c => new
        {
            c.ConnectionId,
            c.Name,
            c.ServerName,
            c.DatabaseName,
            c.DbType,
            c.IsActive
        }));
    }

    // 2️⃣ Test a connection
    [HttpPost("connections/{connectionId}/test")]
    public async Task<IActionResult> TestConnection(int connectionId)
    {
        var (success, message) = await _connectionService.TestConnectionAsync(connectionId);
        return Ok(new { success, message });
    }

    // 3️⃣ Get schemas from a connection
    [HttpGet("connections/{connectionId}/schemas")]
    public async Task<IActionResult> GetSchemas(int connectionId)
    {
        try
        {
            var schemas = await _connectionService.GetSchemasAsync(connectionId);
            return Ok(schemas);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // 4️⃣ Get tables from a schema
    [HttpGet("connections/{connectionId}/schemas/{schemaName}/tables")]
    public async Task<IActionResult> GetTables(int connectionId, string schemaName)
    {
        try
        {
            var tables = await _connectionService.GetTablesAsync(connectionId, schemaName);
            return Ok(tables);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // 5️⃣ Get columns from a table
    [HttpGet("connections/{connectionId}/schemas/{schemaName}/tables/{tableName}/columns")]
    public async Task<IActionResult> GetColumns(
        int connectionId, string schemaName, string tableName)
    {
        try
        {
            var columns = await _connectionService.GetColumnsAsync(
                connectionId, schemaName, tableName);
            return Ok(columns);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // 6️⃣ Get foreign key relationships in a schema
    [HttpGet("connections/{connectionId}/schemas/{schemaName}/relationships")]
    public async Task<IActionResult> GetRelationships(int connectionId, string schemaName)
    {
        try
        {
            var relationships = await _connectionService.GetRelationshipsAsync(
                connectionId, schemaName);
            return Ok(relationships);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // 7️⃣ Get databases from a server (for adding new connections)
    [HttpPost("servers/databases")]
    public async Task<IActionResult> GetDatabases([FromBody] ServerCredentials credentials)
    {
        try
        {
            var databases = await _connectionService.GetDatabasesAsync(
                credentials.ServerName,
                credentials.AuthType,
                credentials.Username,
                credentials.Password);

            return Ok(databases);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class ServerCredentials
{
    public string ServerName { get; set; } = string.Empty;
    public string AuthType { get; set; } = "Windows";
    public string? Username { get; set; }
    public string? Password { get; set; }
}