namespace CrmApp.Tests;

public class CustomerPaginationTests
{
    [Fact]
    public void Pagination_does_not_skip_the_tenth_customer()
    {
        var pagination = new CustomerPagination(pageSize: 10);
        var customers = Enumerable.Range(1, 11)
            .Select(id => new Customer { Id = id })
            .ToList();

        var firstPage = pagination.GetPage(customers, 0);
        var secondPage = pagination.GetPage(customers, 1);

        Assert.Equal(Enumerable.Range(1, 10), firstPage.Select(customer => customer.Id));
        Assert.Equal(new[] { 11 }, secondPage.Select(customer => customer.Id));
    }
}
