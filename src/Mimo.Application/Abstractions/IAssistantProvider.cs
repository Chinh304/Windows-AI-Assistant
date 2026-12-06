using System.Text.Json;

namespace Mimo.Application.Abstractions;

public sealed record ChatMessage(string Role, string Content);
public sealed record ToolDefinition(string Name, string Description, JsonElement Parameters);
public sealed record ToolCall(string Id, string Name, JsonElement Arguments);
public sealed record AssistantRequest(
    Guid TurnId, IReadOnlyList<ChatMessage> Messages, IReadOnlyList<ToolDefinition> Tools);
public enum ProviderEventKind { TextDelta, ToolCallCompleted, Completed }
public sealed record ProviderEvent(ProviderEventKind Kind, string? Text = null, ToolCall? ToolCall = null);

/// <summary>Future Ollama/Gemini adapters must emit only complete tool calls and honor cancellation.</summary>
public interface IAssistantProvider
{
    string Id { get; }
    IAsyncEnumerable<ProviderEvent> StreamAsync(
        AssistantRequest request, CancellationToken cancellationToken = default);
}
