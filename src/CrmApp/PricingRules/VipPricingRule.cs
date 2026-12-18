namespace CrmApp.PricingRules;

public class VipPricingRule : IPricingRule
{
    public string CustomerType => "VIP";

    public double Calculate(Customer customer, double price) => price * 1.25 - price * 0.2;
}
