using Microsoft.Data.Sqlite;
using Mimo.Infrastructure.Storage;

namespace Mimo.Infrastructure.Tests;

public sealed class SqliteNoteRepositoryTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "mimo-tests", Guid.NewGuid().ToString("N"));
    private string DatabasePath => Path.Combine(root, "notes.db");

    [Fact]
    public void NotesSurviveReopeningWithVietnameseAndSqlCharactersIntact()
    {
        var first = new SqliteNoteRepository(DatabasePath);
        var note = first.Save("Ghi chú 'cá nhân'", "Uống nước; DROP TABLE Notes; — đây chỉ là văn bản.");
        var reopened = new SqliteNoteRepository(DatabasePath);
        var loaded = Assert.Single(reopened.GetAll());
        Assert.Equal(note, loaded);
    }

    [Theory]
    [InlineData("", "nội dung")]
    [InlineData("  ", "nội dung")]
    [InlineData("tiêu đề", "")]
    public void InvalidNotesDoNotChangeDatabase(string title, string content)
    {
        var repository = new SqliteNoteRepository(DatabasePath);
        Assert.ThrowsAny<ArgumentException>(() => repository.Save(title, content));
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void NewestSavedNoteIsFirst()
    {
        var repository = new SqliteNoteRepository(DatabasePath);
        repository.Save("Cũ", "Một");
        var latest = repository.Save("Mới", "Hai");
        Assert.Equal(latest.Id, repository.GetAll()[0].Id);
    }

    [Fact]
    public void ANewerDatabaseSchemaIsNotDowngraded()
    {
        _ = new SqliteNoteRepository(DatabasePath);
        using (var connection = new SqliteConnection($"Data Source={DatabasePath};Pooling=False"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA user_version = 99";
            command.ExecuteNonQuery();
        }
        Assert.Throws<InvalidOperationException>(() => new SqliteNoteRepository(DatabasePath));
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }
}
