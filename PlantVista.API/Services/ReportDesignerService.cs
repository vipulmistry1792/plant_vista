// PlantVista.API/Services/ReportDesignerService.cs
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.DTOs;
using PlantVista.API.Models;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace PlantVista.API.Services;

public class ReportDesignerService
{
    private readonly PlantVistaDbContext _context;
    private readonly ConnectionService _connectionService;
    private readonly LicenseService _licenseService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ReportDesignerService(
        PlantVistaDbContext context,
        ConnectionService connectionService,
        LicenseService licenseService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _connectionService = connectionService;
        _licenseService = licenseService;
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetCurrentUsername()
    {
        return _httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.Name)?.Value ?? "System";
    }

    // ==================== SAVE REPORT ====================
    
    /// <summary>
    /// Save or update a complete report definition
    /// </summary>
    public async Task<(bool Success, int ReportId, string Message)> SaveReportAsync(SaveReportRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var username = GetCurrentUsername();
            ReportMaster report;
            
            // 1️⃣ Save/Update ReportMaster
            if (request.ReportId.HasValue && request.ReportId.Value > 0)
            {
                // Update existing report
                report = await _context.ReportMasters
                    .Include(r => r.DataSources)
                    .Include(r => r.Joins)
                    .Include(r => r.Columns)
                    .Include(r => r.Filters)
                    .Include(r => r.Visualizations)
                    .FirstOrDefaultAsync(r => r.ReportId == request.ReportId.Value);
                
                if (report == null)
                    return (false, 0, "Report not found");
                
                report.ReportName = request.ReportName;
                report.ReportType = request.ReportType;
                report.Description = request.Description;
                report.DateTimeColumn = request.DateTimeColumn;
                report.IsActive = request.IsActive;
                report.LayoutJson = request.LayoutJson;
                report.UpdatedAt = DateTime.UtcNow;
                report.UpdatedBy = username;
                
                // Clear existing child records (cascade delete alternative)
                _context.ReportDataSources.RemoveRange(report.DataSources);
                _context.ReportJoins.RemoveRange(report.Joins);
                _context.ReportColumns.RemoveRange(report.Columns);
                if (report.Filters != null) _context.ReportFilters.RemoveRange(report.Filters);
                if (report.Visualizations != null) _context.ReportVisualizations.RemoveRange(report.Visualizations);
                
                await _context.SaveChangesAsync();
            }
            else
            {
                // Create new report
                report = new ReportMaster
                {
                    ReportName = request.ReportName,
                    ReportType = request.ReportType,
                    Description = request.Description,
                    DateTimeColumn = request.DateTimeColumn,
                    IsActive = request.IsActive,
                    LayoutJson = request.LayoutJson,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = username
                };
                
                _context.ReportMasters.Add(report);
                await _context.SaveChangesAsync(); // Get ReportId
            }
            
            // 2️⃣ Save DataSources
            foreach (var ds in request.DataSources)
            {
                _context.ReportDataSources.Add(new ReportDataSource
                {
                    ReportId = report.ReportId,
                    ConnectionId = ds.ConnectionId,
                    SchemaName = ds.SchemaName,
                    TableName = ds.TableName,
                    Alias = ds.Alias
                });
            }
            
            // 3️⃣ Save Joins
            foreach (var join in request.Joins)
            {
                _context.ReportJoins.Add(new ReportJoin
                {
                    ReportId = report.ReportId,
                    JoinType = join.JoinType,
                    LeftAlias = join.LeftAlias,
                    LeftColumn = join.LeftColumn,
                    RightAlias = join.RightAlias,
                    RightColumn = join.RightColumn
                });
            }
            
            // 4️⃣ Save Columns
            foreach (var col in request.Columns)
            {
                _context.ReportColumns.Add(new ReportColumn
                {
                    ReportId = report.ReportId,
                    DataSourceAlias = col.DataSourceAlias,
                    ColumnName = col.ColumnName,
                    DisplayName = col.DisplayName,
                    OrderNo = col.OrderNo,
                    DecimalPoints = col.DecimalPoints,
                    ShowTotal = col.ShowTotal,
                    ColumnWidth = col.ColumnWidth,
                    ColorConditionId = col.ColorConditionId,
                    TextListCategoryId = col.TextListCategoryId,
                    AggregationType = col.AggregationType
                });
            }
            
            // 5️⃣ Save Filters
            foreach (var filter in request.Filters)
            {
                _context.ReportFilters.Add(new ReportFilter
                {
                    ReportId = report.ReportId,
                    FilterGroupId = filter.FilterGroupId,
                    ColumnName = filter.ColumnName,
                    Operator = filter.Operator,
                    Value = filter.Value,
                    DataType = filter.DataType,
                    IsParameter = filter.IsParameter,
                    OrderNo = filter.OrderNo
                });
            }
            
            // 6️⃣ Save Visualizations
            foreach (var viz in request.Visualizations)
            {
                _context.ReportVisualizations.Add(new ReportVisualization
                {
                    ReportId = report.ReportId,
                    ChartType = viz.ChartType,
                    Title = viz.Title,
                    XAxisColumn = viz.XAxisColumn,
                    YAxisColumn = viz.YAxisColumn,
                    SeriesColumn = viz.SeriesColumn,
                    ColorScheme = viz.ColorScheme,
                    ConfigJson = viz.ConfigJson
                });
            }
            
            // 7️⃣ Create Version Snapshot
            await CreateVersionSnapshotAsync(report.ReportId, request.ChangeDescription, username);
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return (true, report.ReportId, "Report saved successfully");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, 0, $"Error saving report: {ex.Message}");
        }
    }

    // ==================== GET REPORT ====================
    
    /// <summary>
    /// Load complete report definition for editing
    /// </summary>
    public async Task<ReportDefinitionResponse?> GetReportAsync(int reportId)
    {
        var report = await _context.ReportMasters
            .Include(r => r.DataSources)
            .Include(r => r.Joins)
            .Include(r => r.Columns)
            .Include(r => r.Filters)
            .Include(r => r.Visualizations)
            .Include(r => r.Versions)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ReportId == reportId);
        
        if (report == null) return null;
        
        return new ReportDefinitionResponse
        {
            ReportId = report.ReportId,
            ReportName = report.ReportName ?? string.Empty,
            ReportType = report.ReportType,
            Description = report.Description,
            DateTimeColumn = report.DateTimeColumn,
            IsActive = report.IsActive,
            CreatedBy = report.CreatedBy,
            CreatedAt = report.CreatedAt,
            UpdatedBy = report.UpdatedBy,
            UpdatedAt = report.UpdatedAt,
            LayoutJson = report.LayoutJson ?? "{}",
            CurrentVersion = report.Versions?.Max(v => v.VersionNumber) ?? 1,
            
            DataSources = report.DataSources.Select(ds => new ReportDataSourceDto
            {
                DataSourceId = ds.DataSourceId,
                ConnectionId = ds.ConnectionId,
                SchemaName = ds.SchemaName ?? string.Empty,
                TableName = ds.TableName ?? string.Empty,
                Alias = ds.Alias ?? string.Empty
            }).ToList(),
            
            Joins = report.Joins.Select(j => new ReportJoinDto
            {
                JoinId = j.JoinId,
                JoinType = j.JoinType ?? "INNER",
                LeftAlias = j.LeftAlias ?? string.Empty,
                LeftColumn = j.LeftColumn ?? string.Empty,
                RightAlias = j.RightAlias ?? string.Empty,
                RightColumn = j.RightColumn ?? string.Empty
            }).ToList(),
            
            Columns = report.Columns.Select(c => new ReportColumnDto
            {
                ColumnId = c.ColumnId,
                DataSourceAlias = c.DataSourceAlias ?? string.Empty,
                ColumnName = c.ColumnName ?? string.Empty,
                DisplayName = c.DisplayName ?? string.Empty,
                OrderNo = c.OrderNo ?? 0,
                DecimalPoints = c.DecimalPoints,
                ShowTotal = c.ShowTotal,
                ColumnWidth = c.ColumnWidth,
                ColorConditionId = c.ColorConditionId,
                TextListCategoryId = c.TextListCategoryId,
                AggregationType = c.AggregationType
            }).OrderBy(c => c.OrderNo).ToList(),
            
            Filters = report.Filters?.Select(f => new ReportFilterDto
            {
                FilterId = f.FilterId,
                FilterGroupId = f.FilterGroupId,
                ColumnName = f.ColumnName,
                Operator = f.Operator,
                Value = f.Value,
                DataType = f.DataType,
                IsParameter = f.IsParameter,
                OrderNo = f.OrderNo
            }).OrderBy(f => f.OrderNo).ToList() ?? new(),
            
            Visualizations = report.Visualizations?.Select(v => new ReportVisualizationDto
            {
                VisualizationId = v.VisualizationId,
                ChartType = v.ChartType,
                Title = v.Title,
                XAxisColumn = v.XAxisColumn,
                YAxisColumn = v.YAxisColumn,
                SeriesColumn = v.SeriesColumn,
                ColorScheme = v.ColorScheme,
                ConfigJson = v.ConfigJson
            }).ToList() ?? new()
        };
    }

    // ==================== PREVIEW REPORT ====================
    
    /// <summary>
    /// Preview report without saving (for real-time design)
    /// </summary>
    public async Task<ReportExecutionResult> PreviewReportAsync(PreviewReportRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Validate we have at least one data source
            if (!request.DataSources.Any())
                return new ReportExecutionResult 
                { 
                    Success = false, 
                    Message = "At least one data source is required" 
                };
            
            // Build SQL
            var sql = BuildSqlQuery(
                request.DataSources,
                request.Joins,
                request.Columns,
                request.Filters,
                request.Parameters ?? new(),
                request.PreviewRowLimit ?? 100
            );
            
            // Get connection from first data source
            var connectionId = request.DataSources.First().ConnectionId;
            
            // Execute query
            var data = await ExecuteQueryAsync(connectionId, sql);
            
            stopwatch.Stop();
            
            return new ReportExecutionResult
            {
                Success = true,
                Message = "Preview executed successfully",
                Data = data,
                RowCount = data.Count,
                TotalRows = data.Count,
                ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds,
                GeneratedSql = sql // Include for debugging
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new ReportExecutionResult
            {
                Success = false,
                Message = $"Preview failed: {ex.Message}",
                ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
    }

    // ==================== EXECUTE REPORT ====================
    
    /// <summary>
    /// Execute a saved report with runtime parameters
    /// </summary>
    public async Task<ReportExecutionResult> ExecuteReportAsync(
        int reportId, 
        Dictionary<string, object> parameters,
        int? rowLimit = null)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // 1️⃣ License check
            var isLicenseValid = await _licenseService.IsLicenseValidAsync();
            if (!isLicenseValid)
            {
                return new ReportExecutionResult
                {
                    Success = false,
                    Message = "Invalid license. Please contact support."
                };
            }

            // 2️⃣ Load report definition
            var report = await _context.ReportMasters
                .Include(r => r.DataSources)
                .Include(r => r.Joins)
                .Include(r => r.Columns)
                .Include(r => r.Filters)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReportId == reportId && r.IsActive);
            
            if (report == null)
            {
                return new ReportExecutionResult
                {
                    Success = false,
                    Message = "Report not found or inactive"
                };
            }
            
            // 3️⃣ Validate required parameters
            var requiredParams = report.Filters?
                .Where(f => f.IsParameter)
                .Select(f => f.ColumnName)
                .ToList() ?? new();
            
            var missingParams = requiredParams
                .Where(p => !parameters.ContainsKey(p))
                .ToList();
            
            if (missingParams.Any())
            {
                return new ReportExecutionResult
                {
                    Success = false,
                    Message = $"Missing required parameters: {string.Join(", ", missingParams)}"
                };
            }
            
            // 4️⃣ Build SQL
            var dataSources = report.DataSources.Select(ds => new ReportDataSourceDto
            {
                ConnectionId = ds.ConnectionId,
                SchemaName = ds.SchemaName ?? string.Empty,
                TableName = ds.TableName ?? string.Empty,
                Alias = ds.Alias ?? string.Empty
            }).ToList();
            
            var joins = report.Joins.Select(j => new ReportJoinDto
            {
                JoinType = j.JoinType ?? "INNER",
                LeftAlias = j.LeftAlias ?? string.Empty,
                LeftColumn = j.LeftColumn ?? string.Empty,
                RightAlias = j.RightAlias ?? string.Empty,
                RightColumn = j.RightColumn ?? string.Empty
            }).ToList();
            
            var columns = report.Columns.Select(c => new ReportColumnDto
            {
                DataSourceAlias = c.DataSourceAlias ?? string.Empty,
                ColumnName = c.ColumnName ?? string.Empty,
                DisplayName = c.DisplayName ?? string.Empty,
                AggregationType = c.AggregationType
            }).OrderBy(c => c.OrderNo).ToList();
            
            var filters = report.Filters?.Select(f => new ReportFilterDto
            {
                ColumnName = f.ColumnName,
                Operator = f.Operator,
                Value = f.Value,
                DataType = f.DataType,
                IsParameter = f.IsParameter
            }).ToList() ?? new();
            
            var sql = BuildSqlQuery(dataSources, joins, columns, filters, parameters, rowLimit);
            
            // 5️⃣ Execute query
            var connectionId = dataSources.First().ConnectionId;
            var data = await ExecuteQueryAsync(connectionId, sql);
            
            stopwatch.Stop();
            
            return new ReportExecutionResult
            {
                Success = true,
                Message = "Report executed successfully",
                Data = data,
                RowCount = data.Count,
                TotalRows = data.Count, // TODO: Implement pagination count
                ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new ReportExecutionResult
            {
                Success = false,
                Message = $"Execution failed: {ex.Message}",
                ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
    }

    // ==================== VERSION MANAGEMENT ====================
    
    public async Task<List<ReportVersionResponse>> GetVersionsAsync(int reportId)
    {
        var versions = await _context.ReportVersions
            .Where(v => v.ReportId == reportId)
            .OrderByDescending(v => v.VersionNumber)
            .AsNoTracking()
            .ToListAsync();
        
        var currentVersion = versions.FirstOrDefault()?.VersionNumber ?? 0;
        
        return versions.Select(v => new ReportVersionResponse
        {
            VersionId = v.VersionId,
            ReportId = v.ReportId,
            VersionNumber = v.VersionNumber,
            ChangeDescription = v.ChangeDescription,
            CreatedBy = v.CreatedBy,
            CreatedAt = v.CreatedAt,
            IsCurrent = v.VersionNumber == currentVersion
        }).ToList();
    }
    
    public async Task<(bool Success, string Message)> RollbackToVersionAsync(int versionId)
    {
        var version = await _context.ReportVersions
            .FirstOrDefaultAsync(v => v.VersionId == versionId);
        
        if (version == null)
            return (false, "Version not found");
        
        if (string.IsNullOrEmpty(version.ConfigSnapshot))
            return (false, "Version snapshot is empty");
        
        try
        {
            var snapshot = JsonSerializer.Deserialize<SaveReportRequest>(version.ConfigSnapshot);
            if (snapshot == null)
                return (false, "Invalid version snapshot");
            
            snapshot.ReportId = version.ReportId;
            snapshot.ChangeDescription = $"Rolled back to version {version.VersionNumber}";
            
            var result = await SaveReportAsync(snapshot);
            return (result.Success, result.Message);
        }
        catch (Exception ex)
        {
            return (false, $"Rollback failed: {ex.Message}");
        }
    }

    // ==================== REPORT LIST ====================
    
    public async Task<List<ReportListItemResponse>> GetAllReportsAsync()
    {
        var reports = await _context.ReportMasters
            .Include(r => r.Versions)
            .Include(r => r.Visualizations)
            .Where(r => !r.IsDeleted)
            .OrderByDescending(r => r.UpdatedAt ?? r.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
        
        return reports.Select(r => new ReportListItemResponse
        {
            ReportId = r.ReportId,
            ReportName = r.ReportName ?? string.Empty,
            ReportType = r.ReportType,
            Description = r.Description,
            IsActive = r.IsActive,
            CreatedBy = r.CreatedBy,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt,
            VersionCount = r.Versions?.Count ?? 0,
            HasVisualizations = r.Visualizations?.Any() ?? false
        }).ToList();
    }

    public async Task<(bool Success, string Message)> DeleteReportAsync(int reportId)
    {
        var report = await _context.ReportMasters.FindAsync(reportId);
        if (report == null)
            return (false, "Report not found");
        
        // Soft delete
        report.IsDeleted = true;
        report.DeletedAt = DateTime.UtcNow;
        report.DeletedBy = GetCurrentUsername();
        
        await _context.SaveChangesAsync();
        return (true, "Report deleted successfully");
    }

    // ==================== PRIVATE HELPERS ====================
    
    private async Task CreateVersionSnapshotAsync(int reportId, string? changeDescription, string username)
    {
        var report = await GetReportAsync(reportId);
        if (report == null) return;
        
        var snapshot = new SaveReportRequest
        {
            ReportId = report.ReportId,
            ReportName = report.ReportName,
            ReportType = report.ReportType,
            Description = report.Description,
            DateTimeColumn = report.DateTimeColumn,
            IsActive = report.IsActive,
            DataSources = report.DataSources,
            Joins = report.Joins,
            Columns = report.Columns,
            Filters = report.Filters,
            Visualizations = report.Visualizations,
            LayoutJson = report.LayoutJson
        };
        
        var maxVersion = await _context.ReportVersions
            .Where(v => v.ReportId == reportId)
            .MaxAsync(v => (int?)v.VersionNumber) ?? 0;
        
        _context.ReportVersions.Add(new ReportVersion
        {
            ReportId = reportId,
            VersionNumber = maxVersion + 1,
            ChangeDescription = changeDescription,
            ConfigSnapshot = JsonSerializer.Serialize(snapshot),
            CreatedBy = username,
            CreatedAt = DateTime.UtcNow
        });
    }
    
    private string BuildSqlQuery(
        List<ReportDataSourceDto> dataSources,
        List<ReportJoinDto> joins,
        List<ReportColumnDto> columns,
        List<ReportFilterDto> filters,
        Dictionary<string, object> parameters,
        int? rowLimit)
    {
        var sql = new StringBuilder();
        
        // SELECT clause
        sql.Append("SELECT ");
        if (rowLimit.HasValue)
            sql.Append($"TOP {rowLimit} ");
        
        var selectColumns = columns.Select(c =>
        {
            var columnExpr = $"{c.DataSourceAlias}.{c.ColumnName}";
            if (!string.IsNullOrEmpty(c.AggregationType))
                columnExpr = $"{c.AggregationType}({columnExpr})";
            return $"{columnExpr} AS [{c.DisplayName}]";
        });
        sql.AppendLine(string.Join(", ", selectColumns));
        
        // FROM clause
        var mainSource = dataSources.First();
        sql.AppendLine($"FROM {mainSource.SchemaName}.{mainSource.TableName} AS {mainSource.Alias}");
        
        // JOIN clauses
        foreach (var join in joins)
        {
            var rightSource = dataSources.FirstOrDefault(ds => ds.Alias == join.RightAlias);
            if (rightSource != null)
            {
                sql.AppendLine($"{join.JoinType} JOIN {rightSource.SchemaName}.{rightSource.TableName} AS {join.RightAlias}");
                sql.AppendLine($"  ON {join.LeftAlias}.{join.LeftColumn} = {join.RightAlias}.{join.RightColumn}");
            }
        }
        
        // WHERE clause
        if (filters.Any())
        {
            sql.Append("WHERE ");
            var whereConditions = new List<string>();
            
            foreach (var filter in filters)
            {
                var condition = BuildFilterCondition(filter, parameters);
                if (!string.IsNullOrEmpty(condition))
                    whereConditions.Add(condition);
            }
            
            sql.AppendLine(string.Join(" AND ", whereConditions));
        }
        
        // GROUP BY if aggregations exist
        var hasAggregation = columns.Any(c => !string.IsNullOrEmpty(c.AggregationType));
        if (hasAggregation)
        {
            var groupByColumns = columns
                .Where(c => string.IsNullOrEmpty(c.AggregationType))
                .Select(c => $"{c.DataSourceAlias}.{c.ColumnName}");
            
            if (groupByColumns.Any())
                sql.AppendLine($"GROUP BY {string.Join(", ", groupByColumns)}");
        }
        
        return sql.ToString();
    }
    
    private string BuildFilterCondition(ReportFilterDto filter, Dictionary<string, object> parameters)
    {
        var value = filter.IsParameter
            ? (parameters.ContainsKey(filter.ColumnName) ? parameters[filter.ColumnName] : filter.Value)
            : filter.Value;
        
        if (value == null) return string.Empty;
        
        return filter.Operator.ToLower() switch
        {
            "equals" => $"{filter.ColumnName} = '{value}'",
            "contains" => $"{filter.ColumnName} LIKE '%{value}%'",
            "startswith" => $"{filter.ColumnName} LIKE '{value}%'",
            "endswith" => $"{filter.ColumnName} LIKE '%{value}'",
            ">" => $"{filter.ColumnName} > '{value}'",
            "<" => $"{filter.ColumnName} < '{value}'",
            ">=" => $"{filter.ColumnName} >= '{value}'",
            "<=" => $"{filter.ColumnName} <= '{value}'",
            "between" => BuildBetweenCondition(filter.ColumnName, value),
            "in" => $"{filter.ColumnName} IN ({value})",
            "notin" => $"{filter.ColumnName} NOT IN ({value})",
            _ => string.Empty
        };
    }
    
    private string BuildBetweenCondition(string columnName, object value)
    {
        var parts = value.ToString()?.Split(',');
        if (parts?.Length == 2)
            return $"{columnName} BETWEEN '{parts[0].Trim()}' AND '{parts[1].Trim()}'";
        return string.Empty;
    }
    
    private async Task<List<Dictionary<string, object>>> ExecuteQueryAsync(int connectionId, string sql)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");
        
        var connectionString = _connectionService.BuildConnectionString(connection);
        var results = new List<Dictionary<string, object>>();
        
        using var dbConnection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
        await dbConnection.OpenAsync();
        
        using var command = dbConnection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 30;
        
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var value = reader.GetValue(i);
                row[reader.GetName(i)] = value == DBNull.Value ? null! : value;
            }
            results.Add(row);
        }
        
        return results;
    }
}
