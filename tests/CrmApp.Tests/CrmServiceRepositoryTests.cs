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

        var firstService = new CrmService(firstRepository, new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());
        var secondService = new CrmService(secondRepository, new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());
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
        var firstService = new CrmService(new FakeCustomerRepository(), new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());
        var secondService = new CrmService(new FakeCustomerRepository(), new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());
        var note = new Note
        {
            CustomerId = 1,
            Text = "Ring om offerten"
        };

        firstService.AddNote(note);

        Assert.Same(note, Assert.Single(firstService.GetNotes()));
        Assert.Empty(secondService.GetNotes());
    }

    [Fact]
    public void Update_saves_changes_when_repository_returns_a_copy()
    {
        var repository = new CopyingCustomerRepository(new Customer
        {
            Id = 1,
            Name = "Anna",
            Email = "anna@example.test"
        });
        var service = new CrmService(repository, new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());

        service.Update(new Customer
        {
            Id = 1,
            Name = "Anna Ny",
            Email = "anna.ny@example.test"
        });

        Assert.Equal("Anna Ny", repository.GetById(1)?.Name);
    }

    [Fact]
    public void Archive_saves_status_when_repository_returns_a_copy()
    {
        var repository = new CopyingCustomerRepository(new Customer
        {
            Id = 1,
            Name = "Anna",
            Status = "Active"
        });
        var service = new CrmService(repository, new FakeNoteRepository(), new CustomerCsvExporter(), new CustomerStatsCalculator());

        service.Archive(1);

        Assert.Equal("Arkiverad", repository.GetById(1)?.Status);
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

        public void Update(Customer customer)
        {
            var index = _customers.FindIndex(existing => existing.Id == customer.Id);

            if (index >= 0)
            {
                _customers[index] = customer;
            }
        }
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

public class CopyingCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    public CopyingCustomerRepository(Customer customer)
    {
        _customers = new List<Customer> { customer };
    }

    public IReadOnlyList<Customer> GetAll() =>
        _customers.Select(Copy).ToList();

    public Customer? GetById(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        return customer is null ? null : Copy(customer);
    }

    public void Add(Customer customer) => _customers.Add(Copy(customer));

    public void Delete(int id) =>
        _customers.RemoveAll(customer => customer.Id == id);

    private static Customer Copy(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Email = customer.Email,
        Company = customer.Company,
        Type = customer.Type,
        Status = customer.Status,
        DealValue = customer.DealValue
    };

    public void Update(Customer customer)
    {
        var index = _customers.FindIndex(existing => existing.Id == customer.Id);

        if (index >= 0)
        {
            _customers[index] = Copy(customer);
        }
    }
}
