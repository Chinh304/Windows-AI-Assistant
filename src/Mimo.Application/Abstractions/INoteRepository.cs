using Mimo.Core.Notes;

namespace Mimo.Application.Abstractions;

public interface INoteRepository
{
    Note Save(string title, string content);
    IReadOnlyList<Note> GetAll();
}
