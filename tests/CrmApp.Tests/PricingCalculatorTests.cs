using CrmApp.PricingRules;

namespace CrmApp.Tests;

public class PricingCalculatorTests
{
    [Fact]
    public void Matching_customer_type_uses_its_pricing_rule()
    {
        var calculator = new PricingCalculator(new List<IPricingRule>
        {
            new TestPricingRule("Other", 20),
            new TestPricingRule("Test", 80)
        });
        var otherCustomer = new Customer { Type = "Other" };
        var testCustomer = new Customer { Type = "Test" };

        var otherResult = calculator.Calculate(otherCustomer, 100);
        var testResult = calculator.Calculate(testCustomer, 100);

        Assert.Equal(20, otherResult);
        Assert.Equal(80, testResult);
    }

    [Fact]
    public void Unknown_customer_type_uses_standard_rule()
    {
        var calculator = new PricingCalculator(new List<IPricingRule>
        {
            new TestPricingRule("Standard", 77),
            new TestPricingRule("VIP", 105)
        });
        var customer = new Customer { Type = "Unknown" };

        var result = calculator.Calculate(customer, 100);

        Assert.Equal(77, result);
    }

    [Theory]
    [InlineData("Standard", 125)]
    [InlineData("Premium", 112.5)]
    [InlineData("VIP", 105)]
    [InlineData("Unknown", 125)]
    public void Real_pricing_rules_give_the_same_prices_as_before(string customerType, double expected)
    {
        var calculator = new PricingCalculator(new List<IPricingRule>
        {
            new StandardPricingRule(),
            new PremiumPricingRule(),
            new VipPricingRule()
        });
        var customer = new Customer { Type = customerType };

        var result = calculator.Calculate(customer, 100);

        Assert.Equal(expected, result);
    }

    private class TestPricingRule(string customerType, double result) : IPricingRule
    {
        public string CustomerType => customerType;

        public double Calculate(Customer customer, double price) => result;
    }
}
