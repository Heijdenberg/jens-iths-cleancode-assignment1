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

    [Fact]
    public void DeleteNote_removes_only_the_matching_note()
    {
        var service = new NoteService(new InMemoryNoteRepository(new List<Note>()));
        var noteToDelete = new Note { CustomerId = 1, Text = "Ring om offerten" };
        var noteToKeep = new Note { CustomerId = 2, Text = "Skicka avtal" };

        service.AddNote(noteToDelete);
        service.AddNote(noteToKeep);

        service.DeleteNote(noteToDelete.Id);

        Assert.Same(noteToKeep, Assert.Single(service.GetNotes()));
    }

    [Fact]
    public void AddNote_uses_the_injected_note_repository()
    {
        var firstService = new NoteService(new InMemoryNoteRepository(new List<Note>()));
        var secondService = new NoteService(new InMemoryNoteRepository(new List<Note>()));
        var note = new Note { CustomerId = 1, Text = "Ring om offerten" };

        firstService.AddNote(note);

        Assert.Same(note, Assert.Single(firstService.GetNotes()));
        Assert.Empty(secondService.GetNotes());
    }

    [Fact]
    public void AddNote_after_delete_does_not_reuse_id()
    {
        var service = new NoteService(new InMemoryNoteRepository(new List<Note>()));
        var firstNote = new Note { CustomerId = 1, Text = "Ring om offerten" };
        var secondNote = new Note { CustomerId = 2, Text = "Skicka avtal" };
        service.AddNote(firstNote);
        service.AddNote(secondNote);

        service.DeleteNote(secondNote.Id);

        var thirdNote = new Note { CustomerId = 3, Text = "Boka möte" };
        service.AddNote(thirdNote);

        Assert.Equal(1, firstNote.Id);
        Assert.Equal(2, secondNote.Id);
        Assert.Equal(3, thirdNote.Id);
    }
}
