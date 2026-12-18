namespace CrmApp.Tests;

public class CustomerCsvExporterTests
{
    [Fact]
    public void Export_returns_header_and_one_row_per_given_customer()
    {
        var exporter = new CustomerCsvExporter();
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB" },
            new Customer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget" }
        };

        var result = exporter.Export(customers);

        Assert.Equal(
            "id;namn;epost\n" +
            "1;Anna Exempel;anna@example.test\n" +
            "2;Bo Testsson;bo@example.test\n",
            result);
    }

    [Fact]
    public void Export_quotes_customer_name_containing_line_break()
    {
        var exporter = new CustomerCsvExporter();
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna\nExempel", Email = "anna@example.test" }
        };

        var result = exporter.Export(customers);

        Assert.Equal(
            "id;namn;epost\n" +
            "1;\"Anna\nExempel\";anna@example.test\n",
            result);
    }

    [Fact]
    public void Export_quotes_customer_name_containing_semicolon()
    {
        var exporter = new CustomerCsvExporter();
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna; Exempel", Email = "anna@example.test" }
        };

        var result = exporter.Export(customers);

        Assert.Equal(
            "id;namn;epost\n" +
            "1;\"Anna; Exempel\";anna@example.test\n",
            result);
    }

    [Fact]
    public void Export_doubles_quotes_in_customer_name_and_quotes_the_field()
    {
        var exporter = new CustomerCsvExporter();
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna \"A\" Exempel", Email = "anna@example.test" }
        };

        var result = exporter.Export(customers);

        Assert.Equal(
            "id;namn;epost\n" +
            "1;\"Anna \"\"A\"\" Exempel\";anna@example.test\n",
            result);
    }
}
