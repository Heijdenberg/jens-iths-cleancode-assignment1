namespace CrmApp.PricingRules;

public class PremiumPricingRule : IPricingRule
{
    public string CustomerType => "Premium";

    public double Calculate(Customer customer, double price) => (price - price * 0.1) * 1.25;
}
