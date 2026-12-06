using System.Text.Json;
using System.Text.Json.Serialization;
using Mimo.Core.Avatar;

namespace Mimo.Infrastructure.Avatar;

public static class ExpressionCatalog
{
    private sealed record Catalog([property: JsonPropertyName("expressions")] ExpressionDefinition[] Expressions);

    public static IReadOnlyList<ExpressionDefinition> Load(string path)
    {
        var catalog = JsonSerializer.Deserialize<Catalog>(File.ReadAllText(path));
        var expressions = catalog?.Expressions
            ?? throw new InvalidDataException("Danh mục biểu cảm không hợp lệ.");
        if (expressions.Length != 32 ||
            expressions.Any(x => string.IsNullOrWhiteSpace(x.Key) || string.IsNullOrWhiteSpace(x.Name)) ||
            expressions.Select(x => x.Id).Distinct().Count() != 32 ||
            expressions.Select(x => x.Key).Distinct().Count() != 32)
            throw new InvalidDataException("MIMO cần đúng 32 biểu cảm có ID và key duy nhất.");
        return expressions;
    }
}
