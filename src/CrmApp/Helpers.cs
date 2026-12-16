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

    public static double OldCalc(double a, int t)
    {
        // gammal prisberäkning, används inte längre
        if (t == 1) return a * 1.25;
        if (t == 2) return a * 1.125;
        return a * 1.05;
    }
}

public static class Pricing
{
    public static double Calc(Customer customer, double price)
    {
        double result;

        if (customer.Type == "Standard")
        {
            result = price * 1.25;
        }
        else if (customer.Type == "Premium")
        {
            result = (price - price * 0.1) * 1.25;
        }
        else if (customer.Type == "VIP")
        {
            result = price * 1.25 - price * 0.2;
        }
        else
        {
            result = price * 1.25;
        }

        return result;
    }
}
