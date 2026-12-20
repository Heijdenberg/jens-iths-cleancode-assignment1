namespace CrmApp.PricingRules;

public class StandardPricingRule : IPricingRule
{
    public string CustomerType => "Standard";

    public double Calculate(Customer customer, double price) => price * 1.25;
}
