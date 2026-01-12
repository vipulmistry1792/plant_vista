// PlantVista.API/Services/ConnectionService.cs
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlantVista.API.Data;
using PlantVista.API.Models;
using System.Data;

namespace PlantVista.API.Services;

public class ConnectionService
{
    private readonly PlantVistaDbContext _context;
    private readonly IConfiguration _config;

    public ConnectionService(PlantVistaDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // Get all available connections
    public async Task<List<DbConnection>> GetConnectionsAsync()
    {
        return await _context.DbConnections
            .Where(c => c.IsActive)
            .ToListAsync();
    }

    // Build connection string from DbConnection
    public string BuildConnectionString(DbConnection connection)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = connection.ServerName,
            InitialCatalog = connection.DatabaseName,
            TrustServerCertificate = true,
            ConnectTimeout = 30
        };

        if (connection.AuthType == "Windows")
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = connection.Username;
            builder.Password = DecryptPassword(connection.EncryptedPassword);
        }

        return builder.ConnectionString;
    }

    // Test connection
    public async Task<(bool Success, string Message)> TestConnectionAsync(int connectionId)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            return (false, "Connection not found");

        try
        {
            var connString = BuildConnectionString(connection);
            await using var sqlConn = new SqlConnection(connString);
            await sqlConn.OpenAsync();

            return (true, "Connection successful");
        }
        catch (Exception ex)
        {
            return (false, $"Connection failed: {ex.Message}");
        }
    }

    // Get databases from server
    public async Task<List<string>> GetDatabasesAsync(string serverName, string authType,
        string? username = null, string? password = null)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = serverName,
            InitialCatalog = "master",
            TrustServerCertificate = true
        };

        if (authType == "Windows")
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = username;
            builder.Password = password;
        }

        var databases = new List<string>();

        try
        {
            await using var conn = new SqlConnection(builder.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT name FROM sys.databases WHERE name NOT IN ('master','tempdb','model','msdb') ORDER BY name",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                databases.Add(reader.GetString(0));
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve databases: {ex.Message}");
        }

        return databases;
    }

    // Get schemas from database
    public async Task<List<string>> GetSchemasAsync(int connectionId)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");

        var connString = BuildConnectionString(connection);
        var schemas = new List<string>();

        await using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(@"
            SELECT SCHEMA_NAME 
            FROM INFORMATION_SCHEMA.SCHEMATA 
            WHERE SCHEMA_NAME NOT IN ('guest','INFORMATION_SCHEMA','sys','db_owner')
            ORDER BY SCHEMA_NAME", conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schemas.Add(reader.GetString(0));
        }

        return schemas;
    }

    // Get tables from schema
    public async Task<List<TableMetadata>> GetTablesAsync(int connectionId, string schemaName)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");

        var connString = BuildConnectionString(connection);
        var tables = new List<TableMetadata>();

        await using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(@"
            SELECT 
                t.TABLE_SCHEMA,
                t.TABLE_NAME,
                t.TABLE_TYPE,
                (SELECT COUNT(*) 
                 FROM INFORMATION_SCHEMA.COLUMNS c 
                 WHERE c.TABLE_SCHEMA = t.TABLE_SCHEMA 
                   AND c.TABLE_NAME = t.TABLE_NAME) AS ColumnCount
            FROM INFORMATION_SCHEMA.TABLES t
            WHERE t.TABLE_SCHEMA = @Schema
              AND t.TABLE_TYPE IN ('BASE TABLE', 'VIEW')
            ORDER BY t.TABLE_NAME", conn);

        cmd.Parameters.AddWithValue("@Schema", schemaName);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tables.Add(new TableMetadata
            {
                SchemaName = reader.GetString(0),
                TableName = reader.GetString(1),
                TableType = reader.GetString(2),
                ColumnCount = reader.GetInt32(3)
            });
        }

        return tables;
    }

    // Get columns from table
    public async Task<List<ColumnMetadata>> GetColumnsAsync(
        int connectionId, string schemaName, string tableName)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");

        var connString = BuildConnectionString(connection);
        var columns = new List<ColumnMetadata>();

        await using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(@"
            SELECT 
                COLUMN_NAME,
                DATA_TYPE,
                IS_NULLABLE,
                CHARACTER_MAXIMUM_LENGTH,
                NUMERIC_PRECISION,
                NUMERIC_SCALE,
                ORDINAL_POSITION
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = @Schema
              AND TABLE_NAME = @Table
            ORDER BY ORDINAL_POSITION", conn);

        cmd.Parameters.AddWithValue("@Schema", schemaName);
        cmd.Parameters.AddWithValue("@Table", tableName);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            columns.Add(new ColumnMetadata
            {
                ColumnName = reader.GetString(0),
                DataType = reader.GetString(1),
                IsNullable = reader.GetString(2) == "YES",
                MaxLength = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                NumericPrecision = reader.IsDBNull(4) ? null : reader.GetByte(4),
                NumericScale = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                OrdinalPosition = reader.GetInt32(6)
            });
        }

        return columns;
    }

    // Get foreign key relationships
    public async Task<List<RelationshipMetadata>> GetRelationshipsAsync(
        int connectionId, string schemaName)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");

        var connString = BuildConnectionString(connection);
        var relationships = new List<RelationshipMetadata>();

        await using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(@"
            SELECT 
                fk.name AS ForeignKeyName,
                OBJECT_SCHEMA_NAME(fk.parent_object_id) AS SourceSchema,
                OBJECT_NAME(fk.parent_object_id) AS SourceTable,
                COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS SourceColumn,
                OBJECT_SCHEMA_NAME(fk.referenced_object_id) AS TargetSchema,
                OBJECT_NAME(fk.referenced_object_id) AS TargetTable,
                COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS TargetColumn
            FROM sys.foreign_keys fk
            INNER JOIN sys.foreign_key_columns fkc 
                ON fk.object_id = fkc.constraint_object_id
            WHERE OBJECT_SCHEMA_NAME(fk.parent_object_id) = @Schema
               OR OBJECT_SCHEMA_NAME(fk.referenced_object_id) = @Schema
            ORDER BY SourceTable, TargetTable", conn);

        cmd.Parameters.AddWithValue("@Schema", schemaName);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            relationships.Add(new RelationshipMetadata
            {
                ForeignKeyName = reader.GetString(0),
                SourceSchema = reader.GetString(1),
                SourceTable = reader.GetString(2),
                SourceColumn = reader.GetString(3),
                TargetSchema = reader.GetString(4),
                TargetTable = reader.GetString(5),
                TargetColumn = reader.GetString(6)
            });
        }

        return relationships;
    }

    // Execute query against specific connection
    public async Task<List<Dictionary<string, object>>> ExecuteQueryAsync(
        int connectionId, string query, Dictionary<string, object>? parameters = null)
    {
        var connection = await _context.DbConnections.FindAsync(connectionId);
        if (connection == null)
            throw new Exception("Connection not found");

        var connString = BuildConnectionString(connection);
        var results = new List<Dictionary<string, object>>();

        await using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(query, conn);

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue($"@{param.Key}", param.Value);
            }
        }

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.GetValue(i);
            }
            results.Add(row);
        }

        return results;
    }

    // Decrypt password (implement based on your encryption method)
    private string? DecryptPassword(string? encryptedPassword)
    {
        if (string.IsNullOrEmpty(encryptedPassword))
            return null;

        // TODO: Implement your decryption logic
        // For now, assuming plaintext (NOT RECOMMENDED for production)
        return encryptedPassword;
    }
}

// Metadata classes
public class TableMetadata
{
    public string SchemaName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string TableType { get; set; } = string.Empty;
    public int ColumnCount { get; set; }
}

public class ColumnMetadata
{
    public string ColumnName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
    public int? MaxLength { get; set; }
    public byte? NumericPrecision { get; set; }
    public int? NumericScale { get; set; }
    public int OrdinalPosition { get; set; }
}

public class RelationshipMetadata
{
    public string ForeignKeyName { get; set; } = string.Empty;
    public string SourceSchema { get; set; } = string.Empty;
    public string SourceTable { get; set; } = string.Empty;
    public string SourceColumn { get; set; } = string.Empty;
    public string TargetSchema { get; set; } = string.Empty;
    public string TargetTable { get; set; } = string.Empty;
    public string TargetColumn { get; set; } = string.Empty;
}