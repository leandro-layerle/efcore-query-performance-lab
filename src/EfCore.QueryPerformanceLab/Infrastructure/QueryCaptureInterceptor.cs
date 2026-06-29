using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EfCore.QueryPerformanceLab.Infrastructure;

public sealed class QueryCaptureInterceptor : DbCommandInterceptor
{
    private readonly AsyncLocal<QueryCaptureSession?> _currentSession = new();

    public QueryCaptureSession BeginCapture()
    {
        var session = new QueryCaptureSession(() => _currentSession.Value = null);
        _currentSession.Value = session;
        return session;
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        Capture(command);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Capture(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        Capture(command);
        return base.ScalarExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        Capture(command);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        Capture(command);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Capture(command);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    private void Capture(DbCommand command)
    {
        _currentSession.Value?.Add(command.CommandText);
    }
}

public sealed class QueryCaptureSession : IDisposable
{
    private readonly Action _onDispose;
    private readonly List<string> _commands = [];
    private bool _disposed;

    internal QueryCaptureSession(Action onDispose)
    {
        _onDispose = onDispose;
    }

    public int CommandCount => _commands.Count;

    public string GetFormattedSql()
    {
        var commands = _commands
            .Select(NormalizeSql)
            .ToList();

        return SqlPrettyFormatter.FormatMany(commands);
    }

    internal void Add(string commandText)
    {
        if (!_disposed)
        {
            _commands.Add(commandText);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _onDispose();
    }

    private static string NormalizeSql(string sql)
    {
        const int maxLength = 30_000;

        var normalized = sql
            .Replace("\r\n", "\n")
            .Trim();

        if (normalized.Length <= maxLength)
        {
            return normalized;
        }

        return normalized[..maxLength] + "\n-- SQL truncated for readability";
    }
}