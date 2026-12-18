namespace CrmApp;

public class CustomerCsvExporter
{
    public string Export(IEnumerable<Customer> customers)
    {
        var csv = "id;namn;epost\n";

        foreach (var customer in customers)
        {
            csv += customer.Id + ";" + customer.Name + ";" + customer.Email + "\n";
        }

        return csv;
    }
}
