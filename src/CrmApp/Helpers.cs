namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        var parts = email.Split('@');

        if (parts.Length != 2)
        {
            return false;
        }

        var localPart = parts[0];
        var domainParts = parts[1].Split('.');

        return localPart.Length > 0
            && domainParts.Length >= 2
            && domainParts.All(part => part.Length > 0);
    }

    public static string Money(double amount)
    {
        return amount + " kr";
    }

    // public static string Money2(double v) { return v.ToString("N2") + " SEK"; }

    public static string Fmt(Customer customer)
    {
        string customerLabel = customer.Name + " (" + customer.Company + ")";

        if (customer.Type == "VIP")
        {
            customerLabel = "** " + customerLabel;
        }

        if (customer.Type == "Premium")
        {
            customerLabel = "* " + customerLabel;
        }

        return customerLabel;
    }
}
