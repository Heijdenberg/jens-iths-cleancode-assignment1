namespace CrmApp;

public interface ICustomerReader
{
    List<Customer> GetAll();
    Customer? GetById(int id);
}
