using CrmApp.Repositories;

namespace CrmApp;

public interface INoteService
{
    List<Note> GetNotes();
    void AddNote(Note note);
    void DeleteNote(int id);
}

public class NoteService(INoteRepository noteRepository) : INoteService
{
    private readonly INoteRepository _noteRepository = noteRepository;

    public List<Note> GetNotes() => _noteRepository.GetAll().ToList();

    public void AddNote(Note note)
    {
        note.Id = _noteRepository.GetAll().Count + 1;

        _noteRepository.Add(note);
    }

    public void DeleteNote(int id) => _noteRepository.Delete(id);
}
