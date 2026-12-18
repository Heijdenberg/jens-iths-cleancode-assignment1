namespace CrmApp.Repositories;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;
    private int _nextId;

    public InMemoryCustomerRepository(List<Customer> customers)
    {
        _customers = customers.ToList();
        _nextId = _customers.Count == 0 ? 1 : _customers.Max(customer => customer.Id) + 1;
    }

    public IReadOnlyList<Customer> GetAll() => _customers;

    public Customer? GetById(int id) =>
        _customers.FirstOrDefault(customer => customer.Id == id);

    public void Add(Customer customer)
    {
        customer.Id = _nextId;
        _nextId++;

        _customers.Add(customer);
    }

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
