namespace CrmApp;

public class CustomerCsvExporter
{
    public string Export(IEnumerable<Customer> customers)
    {
        var csv = "id;namn;epost\n";

        foreach (var customer in customers)
        {
            csv += customer.Id + ";" + EscapeField(customer.Name) + ";" + EscapeField(customer.Email) + "\n";
        }

        return csv;
    }

    private static string EscapeField(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
