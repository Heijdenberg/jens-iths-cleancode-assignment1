using CrmApp.PricingRules;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class PricingRuleRegistrationTests
{
    [Fact]
    public void AddPricingRules_registers_all_existing_pricing_rules()
    {
        var services = new ServiceCollection();

        services.AddPricingRules();

        using var provider = services.BuildServiceProvider();
        var customerTypes = provider
            .GetServices<IPricingRule>()
            .Select(rule => rule.CustomerType)
            .ToList();

        Assert.Contains("Standard", customerTypes);
        Assert.Contains("Premium", customerTypes);
        Assert.Contains("VIP", customerTypes);
    }
}
