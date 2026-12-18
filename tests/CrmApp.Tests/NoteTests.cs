namespace CrmApp.Tests;

public class NoteTests
{
    private static readonly DateTime Today = new(2026, 12, 18, 14, 30, 0);

    [Fact]
    public void Note_due_today_is_not_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 18) };

        Assert.False(note.IsOverdue(Today));
    }

    [Fact]
    public void Note_due_yesterday_is_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 17) };

        Assert.True(note.IsOverdue(Today));
    }

    [Fact]
    public void Done_note_due_yesterday_is_not_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 17), Done = true };

        Assert.False(note.IsOverdue(Today));
    }
}
