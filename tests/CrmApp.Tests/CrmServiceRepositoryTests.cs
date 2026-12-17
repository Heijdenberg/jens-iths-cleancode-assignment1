using CrmApp;
using CrmApp.Repositories;

namespace CrmApp.Tests;

public class CrmServiceRepositoryTests
{
    [Fact]
    public void Add_uses_the_injected_customer_repository()
    {
        var firstRepository = new FakeCustomerRepository();
        var secondRepository = new FakeCustomerRepository();

        var firstService = new CrmService(firstRepository, new FakeNoteRepository());
        var secondService = new CrmService(secondRepository, new FakeNoteRepository());
        var customer = new Customer
        {
            Name = "Erik",
            Email = "erik@example.test"
        };

        firstService.Add(customer);

        Assert.Same(customer, Assert.Single(firstService.GetAll()));
        Assert.Empty(secondService.GetAll());
    }

    [Fact]
    public void AddNote_uses_the_injected_note_repository()
    {
        var firstService = new CrmService(new FakeCustomerRepository(), new FakeNoteRepository());
        var secondService = new CrmService(new FakeCustomerRepository(), new FakeNoteRepository());
        var note = new Note
        {
            CustomerId = 1,
            Text = "Ring om offerten"
        };

        firstService.AddNote(note);

        Assert.Same(note, Assert.Single(firstService.GetNotes()));
        Assert.Empty(secondService.GetNotes());
    }

    private class FakeCustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();

        public IReadOnlyList<Customer> GetAll() => _customers;

        public Customer? GetById(int id) =>
            _customers.FirstOrDefault(customer => customer.Id == id);

        public void Add(Customer customer) => _customers.Add(customer);

        public void Delete(int id) =>
            _customers.RemoveAll(customer => customer.Id == id);
    }

    private class FakeNoteRepository : INoteRepository
    {
        private readonly List<Note> _notes = new();

        public IReadOnlyList<Note> GetAll() => _notes;

        public void Add(Note note) => _notes.Add(note);

        public void Delete(int id) =>
            _notes.RemoveAll(note => note.Id == id);
    }
}
