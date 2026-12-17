namespace CrmApp.Repositories;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;

    public InMemoryNoteRepository(List<Note> notes)
    {
        _notes = notes.ToList();
    }

    public IReadOnlyList<Note> GetAll() => _notes;

    public void Add(Note note) => _notes.Add(note);

    public void Delete(int id) =>
        _notes.RemoveAll(note => note.Id == id);
}
