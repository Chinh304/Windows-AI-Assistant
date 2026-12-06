namespace Mimo.Application.Abstractions;

public sealed record ToolResult(string CallId, bool Success, string Summary);

/// <summary>All providers share one validated, idempotent execution boundary.</summary>
public interface IToolExecutor
{
    Task<ToolResult> ExecuteAsync(
        Guid turnId, ToolCall call, CancellationToken cancellationToken = default);
}
