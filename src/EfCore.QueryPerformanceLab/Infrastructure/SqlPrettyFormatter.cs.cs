using System.Text;
using System.Text.RegularExpressions;

namespace EfCore.QueryPerformanceLab.Infrastructure;

public static class SqlPrettyFormatter
{
    public static string FormatMany(IReadOnlyList<string> sqlCommands)
    {
        if (sqlCommands.Count == 0)
        {
            return "-- No SQL commands were captured.";
        }

        var builder = new StringBuilder();

        for (var i = 0; i < sqlCommands.Count; i++)
        {
            builder.AppendLine($"-- Query {i + 1}");
            builder.AppendLine();
            builder.AppendLine(Format(sqlCommands[i]));
            builder.AppendLine(";");

            if (i < sqlCommands.Count - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    public static string Format(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return string.Empty;
        }

        var normalized = NormalizeWhitespace(sql);

        normalized = BreakBefore(normalized, "FROM");
        normalized = BreakBefore(normalized, "INNER JOIN");
        normalized = BreakBefore(normalized, "LEFT JOIN");
        normalized = BreakBefore(normalized, "RIGHT JOIN");
        normalized = BreakBefore(normalized, "WHERE");
        normalized = BreakBefore(normalized, "ORDER BY");
        normalized = BreakBefore(normalized, "GROUP BY");
        normalized = BreakBefore(normalized, "HAVING");
        normalized = BreakBefore(normalized, "LIMIT");

        normalized = BreakBeforeOn(normalized);
        normalized = FormatSelectColumns(normalized);
        normalized = FormatOrderByColumns(normalized);

        return Cleanup(normalized);
    }

    private static string NormalizeWhitespace(string sql)
    {
        return Regex.Replace(sql.Trim(), @"\s+", " ");
    }

    private static string BreakBefore(string sql, string keyword)
    {
        return Regex.Replace(
            sql,
            $@"\s+{Regex.Escape(keyword)}\s+",
            Environment.NewLine + keyword + " ",
            RegexOptions.IgnoreCase);
    }

    private static string BreakBeforeOn(string sql)
    {
        return Regex.Replace(
            sql,
            @"\s+ON\s+",
            Environment.NewLine + "    ON ",
            RegexOptions.IgnoreCase);
    }

    private static string FormatSelectColumns(string sql)
    {
        return Regex.Replace(
            sql,
            @"SELECT\s+(?<columns>.*?)(?=\nFROM)",
            match =>
            {
                var columns = match.Groups["columns"].Value;
                var formattedColumns = SplitColumns(columns);

                return "SELECT" + Environment.NewLine + formattedColumns;
            },
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
    }

    private static string FormatOrderByColumns(string sql)
    {
        return Regex.Replace(
            sql,
            @"ORDER BY\s+(?<columns>.*?)(?=(\nLIMIT|\nGROUP BY|\nHAVING|$))",
            match =>
            {
                var columns = match.Groups["columns"].Value;
                var formattedColumns = SplitColumns(columns);

                return "ORDER BY" + Environment.NewLine + formattedColumns;
            },
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
    }

    private static string SplitColumns(string columns)
    {
        var parts = columns
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(x => "    " + x);

        return string.Join("," + Environment.NewLine, parts);
    }

    private static string Cleanup(string sql)
    {
        var lines = sql
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Select(x => x.TrimEnd())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        return string.Join(Environment.NewLine, lines);
    }
}