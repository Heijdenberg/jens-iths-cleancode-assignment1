namespace CrmApp.Repositories;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;
    private int _nextId;

    public InMemoryNoteRepository(List<Note> notes)
    {
        _notes = notes.ToList();
        _nextId = _notes.Count == 0 ? 1 : _notes.Max(note => note.Id) + 1;
    }

    public IReadOnlyList<Note> GetAll() => _notes;

    public void Add(Note note)
    {
        note.Id = _nextId;
        _nextId++;

        _notes.Add(note);
    }

    public void Delete(int id) =>
        _notes.RemoveAll(note => note.Id == id);
}
