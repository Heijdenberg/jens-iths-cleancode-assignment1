namespace CrmApp.Repositories;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    public InMemoryCustomerRepository(List<Customer> customers)
    {
        _customers = customers.ToList();
    }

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
