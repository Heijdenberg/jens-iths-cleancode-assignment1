namespace CrmApp.PricingRules;

public interface IPricingRule
{
    string CustomerType { get; }
    double Calculate(Customer customer, double price);
}
