using CrmApp.PricingRules;

namespace CrmApp.Tests;

public class PricingCalculatorTests
{
    [Fact]
    public void Matching_customer_type_uses_its_pricing_rule()
    {
        var calculator = new PricingCalculator(new TestPricingRule());
        var customer = new Customer { Type = "Test" };

        var result = calculator.Calculate(customer, 100);

        Assert.Equal(80, result);
    }

    private class TestPricingRule : IPricingRule
    {
        public string CustomerType => "Test";

        public double Calculate(Customer customer, double price) => 80;
    }
}
