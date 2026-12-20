namespace CrmApp.PricingRules;

public class PricingCalculator(IEnumerable<IPricingRule> rules)
{
    private readonly Dictionary<string, IPricingRule> _rules =
        rules.ToDictionary(rule => rule.CustomerType);

    public double Calculate(Customer customer, double price)
    {
        if (!_rules.TryGetValue(customer.Type, out var rule))
        {
            rule = _rules["Standard"];
        }

        return rule.Calculate(customer, price);
    }
}
