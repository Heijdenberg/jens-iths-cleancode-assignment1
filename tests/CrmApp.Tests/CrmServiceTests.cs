using CrmApp;
using CrmApp.Repositories;
using System.Diagnostics.CodeAnalysis;
using Xunit.Abstractions;

namespace CrmApp.Tests;

public class CrmServiceTests
{
    private readonly ITestOutputHelper _output;
    private readonly CrmService _svc;

    public CrmServiceTests(ITestOutputHelper output)
    {
        _output = output;

        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new Customer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };

        _svc = new CrmService(
            new InMemoryCustomerRepository(customers),
            new CustomerCsvExporter(),
            new CustomerStatsCalculator());
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }

    [Theory]
    [InlineData("anna")]
    [InlineData("ANNA")]
    [InlineData("AnNa")]
    public void Search_finds_customer_by_name_in_any_case(string query)
    {
        var result = _svc.Search(query);

        var match = Assert.Single(result);
        Assert.Equal(1, match.Id);
        Assert.Equal("Anna Exempel", match.Name);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_4()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(4, newCustomer.Id);
    }

    [Fact]
    public void Add_after_deleting_highest_id_does_not_reuse_it()
    {
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "Cecilia", Email = "cecilia@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }

    [Fact]
    public void Add_rejects_email_without_domain()
    {
        var customerWithInvalidEmail = new Customer { Name = "Erik", Email = "erik@" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(customerWithInvalidEmail));
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _svc.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Archiving_a_premium_customer_sets_status_to_arkiverad()
    {
        _svc.Archive(2);

        Assert.Equal("Arkiverad", _svc.GetById(2)?.Status);
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _svc.GetTotalValue();

        Assert.Equal(2230.3, total);
    }

    [Fact]
    public void ExportCsv_returns_header_and_one_row_per_customer()
    {
        string expected = "id;namn;epost\n1;Anna Exempel;anna@example.test\n2;Bo Testsson;bo@example.test\n";
        string result = _svc.ExportCsv();

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Update_changes_existing_customer_fields()
    {
        Customer newCustomer = new Customer();

        newCustomer.Id = 1;
        newCustomer.Name = "Max";
        newCustomer.Email = "email@email.com";
        newCustomer.Company = "MaxCo";
        newCustomer.DealValue = 0.011101;

        _svc.Update(newCustomer);

        Customer? existingCustomer = _svc.GetById(1);

        Assert.NotNull(existingCustomer);
        Assert.Equal(newCustomer.Name, existingCustomer?.Name);
        Assert.Equal(newCustomer.Email, existingCustomer?.Email);
        Assert.Equal(newCustomer.Company, existingCustomer?.Company);
        Assert.Equal(newCustomer.DealValue, existingCustomer?.DealValue);
    }

    [Fact]
    public void Update_rejects_email_without_domain()
    {
        var customerWithInvalidEmail = new Customer
        {
            Id = 1,
            Name = "Anna Exempel",
            Email = "anna@"
        };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(customerWithInvalidEmail));
        Assert.Equal("anna@example.test", _svc.GetById(1)?.Email);
    }

    [Fact]
    public void Update_rejects_email_used_by_another_customer()
    {
        var customerWithTakenEmail = new Customer
        {
            Id = 1,
            Name = "Anna Exempel",
            Email = "bo@example.test"
        };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(customerWithTakenEmail));
        Assert.Equal("anna@example.test", _svc.GetById(1)?.Email);
    }

    [Fact]
    public void Stats_reports_counts_and_average_deal_values()
    {
        var customers = new List<Customer>
        {
            new Customer { Status = "Active", DealValue = 100 },
            new Customer { Status = "Active", DealValue = 300 },
            new Customer { Status = "Lead", DealValue = 50 },
            new Customer { Status = "Lost", DealValue = 20 }
        };

        var inMemoryCustomerRepository = new InMemoryCustomerRepository(customers);

        var svc = new CrmService(
            inMemoryCustomerRepository,
            new CustomerCsvExporter(),
            new CustomerStatsCalculator());

        var result = svc.Stats();

        Assert.Equal(
            "Active: 2 st, snitt 200\n" +
            "Lead: 1 st, snitt 50\n" +
            "Lost: 1 st, snitt 20\n",
            result);
    }

    [Fact]
    public void Archiving_a_standard_customer_sets_status_to_arkiverad()
    {
        _svc.Archive(1);

        Assert.Equal("Arkiverad", _svc.GetById(1)?.Status);
    }

    [Fact]
    public void Archiving_a_missing_customer_does_nothing()
    {
        _svc.Archive(999);
    }

}
