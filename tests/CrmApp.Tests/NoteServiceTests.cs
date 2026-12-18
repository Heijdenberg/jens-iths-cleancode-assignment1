using CrmApp.Repositories;

namespace CrmApp.Tests;

public class NoteServiceTests
{
    [Fact]
    public void AddNote_assigns_id_and_makes_note_available()
    {
        var service = new NoteService(new InMemoryNoteRepository(new List<Note>()));
        var note = new Note { CustomerId = 1, Text = "Ring om offerten" };

        service.AddNote(note);

        Assert.Equal(1, note.Id);
        Assert.Same(note, Assert.Single(service.GetNotes()));
    }
}
