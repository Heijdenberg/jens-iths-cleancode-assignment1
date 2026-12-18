namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        return email.Contains("@");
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
