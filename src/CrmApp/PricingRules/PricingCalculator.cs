namespace CrmApp.PricingRules;

public class PricingCalculator(IEnumerable<IPricingRule> rules)
{
    private readonly Dictionary<string, IPricingRule> _rules =
        rules.ToDictionary(rule => rule.CustomerType);

    public double Calculate(Customer customer, double price)
    {
        var rule = _rules[customer.Type];

        return rule.Calculate(customer, price);
    }
}
