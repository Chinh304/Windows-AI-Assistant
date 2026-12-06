using System.Globalization;
using Microsoft.Data.Sqlite;
using Mimo.Application.Abstractions;
using Mimo.Core.Notes;

namespace Mimo.Infrastructure.Storage;

public sealed class SqliteNoteRepository : INoteRepository
{
    private readonly string connectionString;
    private readonly TimeProvider clock;

    public SqliteNoteRepository(string databasePath, TimeProvider? clock = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
        var path = Path.GetFullPath(databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path, Pooling = false
        }.ToString();
        this.clock = clock ?? TimeProvider.System;
        Initialize();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private void Initialize()
    {
        using var connection = Open();
        using var version = connection.CreateCommand();
        version.CommandText = "PRAGMA user_version";
        var current = Convert.ToInt32(version.ExecuteScalar(), CultureInfo.InvariantCulture);
        if (current > 1)
            throw new InvalidOperationException("Database được tạo bởi phiên bản MIMO mới hơn.");
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Notes (
                Id TEXT PRIMARY KEY,
                Title TEXT NOT NULL,
                Content TEXT NOT NULL,
                CreatedAtUtc TEXT NOT NULL,
                UpdatedAtUtc TEXT NOT NULL
            );
            PRAGMA user_version = 1;
            """;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public Note Save(string title, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        if (title.Length > 200 || content.Length > 100_000)
            throw new ArgumentException("Ghi chú vượt quá giới hạn độ dài.");
        var now = clock.GetUtcNow();
        var note = new Note(Guid.NewGuid(), title.Trim(), content.Trim(), now, now);
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Notes (Id, Title, Content, CreatedAtUtc, UpdatedAtUtc)
            VALUES ($id, $title, $content, $created, $updated)
            """;
        command.Parameters.AddWithValue("$id", note.Id.ToString());
        command.Parameters.AddWithValue("$title", note.Title);
        command.Parameters.AddWithValue("$content", note.Content);
        command.Parameters.AddWithValue("$created", now.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$updated", now.ToString("O", CultureInfo.InvariantCulture));
        command.ExecuteNonQuery();
        return note;
    }

    public IReadOnlyList<Note> GetAll()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Content, CreatedAtUtc, UpdatedAtUtc FROM Notes ORDER BY UpdatedAtUtc DESC, rowid DESC";
        using var reader = command.ExecuteReader();
        var result = new List<Note>();
        while (reader.Read())
            result.Add(new Note(
                Guid.Parse(reader.GetString(0)), reader.GetString(1), reader.GetString(2),
                DateTimeOffset.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                DateTimeOffset.Parse(reader.GetString(4), CultureInfo.InvariantCulture)));
        return result;
    }
}
