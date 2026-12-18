namespace CrmApp;

public class CustomerPagination(int pageSize)
{
    public int PageSize { get; } = pageSize;

    public List<Customer> GetPage(IEnumerable<Customer> customers, int page)
    {
        return customers
            .Skip(page * PageSize)
            .Take(PageSize)
            .ToList();
    }
}
