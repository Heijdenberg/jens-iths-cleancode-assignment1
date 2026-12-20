namespace CrmApp.Repositories;

public interface INoteRepository
{
    IReadOnlyList<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}
