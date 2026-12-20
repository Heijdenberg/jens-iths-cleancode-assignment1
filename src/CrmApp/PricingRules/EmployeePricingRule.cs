namespace CrmApp.PricingRules;

public class EmployeePricingRule : IPricingRule
{
    public string CustomerType => "Anställd";

    public double Calculate(Customer customer, double price) => (price - price * 0.15) * 1.25;
}
