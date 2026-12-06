namespace Mimo.Core.Notes;

public sealed record Note(
    Guid Id, string Title, string Content,
    DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
