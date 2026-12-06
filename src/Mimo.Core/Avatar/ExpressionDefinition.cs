using System.Text.Json.Serialization;

namespace Mimo.Core.Avatar;

public sealed record ExpressionDefinition(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("name_vi")] string Name,
    [property: JsonPropertyName("group")] string Group)
{
    public string DisplayName => $"{Id} · {Name}";
}
