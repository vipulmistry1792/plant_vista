// PlantVista.API/Services/QueryBuilderService.cs
using PlantVista.API.Models;
using System.Text;

namespace PlantVista.API.Services;

public class QueryBuilderService
{
    public string BuildQuery(ReportMaster report)
    {
        var sb = new StringBuilder();

        // SELECT clause
        sb.AppendLine(BuildSelectClause(report.Columns.ToList()));

        // FROM clause
        sb.AppendLine(BuildFromClause(report.DataSources.FirstOrDefault()));

        // JOIN clauses
        foreach (var join in report.Joins)
        {
            sb.AppendLine(BuildJoinClause(join));
        }

        // WHERE clause
        if (report.Filters?.Any() == true)
        {
            sb.AppendLine(BuildWhereClause(report.Filters.ToList()));
        }

        // GROUP BY clause
        if (report.Columns.Any(c => !string.IsNullOrEmpty(c.AggregationType)))
        {
            sb.AppendLine(BuildGroupByClause(report.Columns.ToList()));
        }

        // ORDER BY clause
        sb.AppendLine($"ORDER BY 1");

        return sb.ToString();
    }

    private string BuildSelectClause(List<ReportColumn> columns)
    {
        var selectItems = columns
            .OrderBy(c => c.OrderNo)
            .Select(col =>
            {
                var expr = $"{col.DataSourceAlias}.{col.ColumnName}";

                if (!string.IsNullOrEmpty(col.AggregationType) &&
                    col.AggregationType != "NONE")
                {
                    expr = $"{col.AggregationType}({expr})";
                }

                return $"    {expr} AS [{col.DisplayName}]";
            });

        return $"SELECT\n{string.Join(",\n", selectItems)}";
    }

    private string BuildFromClause(ReportDataSource? dataSource)
    {
        if (dataSource == null)
            return "FROM (SELECT 1) AS Dummy";

        return $"FROM {dataSource.SchemaName}.{dataSource.TableName} AS {dataSource.Alias}";
    }

    private string BuildJoinClause(ReportJoin join)
    {
        return $@"{join.JoinType} JOIN [table] AS {join.RightAlias}
    ON {join.LeftAlias}.{join.LeftColumn} = {join.RightAlias}.{join.RightColumn}";
    }

    private string BuildWhereClause(List<ReportFilter> filters)
    {
        var conditions = filters
            .Select(f => BuildFilterCondition(f));

        return $"WHERE\n    {string.Join("\n    AND ", conditions)}";
    }

    private string BuildFilterCondition(ReportFilter filter)
    {
        return filter.Operator switch
        {
            "equals" => $"{filter.ColumnName} = @{filter.FilterId}",
            "contains" => $"{filter.ColumnName} LIKE '%' + @{filter.FilterId} + '%'",
            "greater_than" => $"{filter.ColumnName} > @{filter.FilterId}",
            "less_than" => $"{filter.ColumnName} < @{filter.FilterId}",
            "between" => $"{filter.ColumnName} BETWEEN @{filter.FilterId}_start AND @{filter.FilterId}_end",
            _ => $"{filter.ColumnName} = @{filter.FilterId}"
        };
    }

    private string BuildGroupByClause(List<ReportColumn> columns)
    {
        var groupByColumns = columns
            .Where(c => string.IsNullOrEmpty(c.AggregationType) || c.AggregationType == "NONE")
            .Select(c => $"{c.DataSourceAlias}.{c.ColumnName}");

        if (!groupByColumns.Any())
            return string.Empty;

        return $"GROUP BY\n    {string.Join(",\n    ", groupByColumns)}";
    }
}
