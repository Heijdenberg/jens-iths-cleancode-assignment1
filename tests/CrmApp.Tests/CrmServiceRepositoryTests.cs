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

        var firstService = new CrmService(firstRepository);
        var secondService = new CrmService(secondRepository);
        var customer = new Customer
        {
            Name = "Erik",
            Email = "erik@example.test"
        };

        firstService.Add(customer);

        Assert.Same(customer, Assert.Single(firstService.GetAll()));
        Assert.Empty(secondService.GetAll());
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
}
