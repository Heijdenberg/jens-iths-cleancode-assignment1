using CrmApp.PricingRules;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class PricingTests
{
    private readonly PricingCalculator _calculator = new(new List<IPricingRule>
    {
        new StandardPricingRule(),
        new PremiumPricingRule(),
        new VipPricingRule()
    });

    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Standard" };

        var result = _calculator.Calculate(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Premium" };

        var result = _calculator.Calculate(customer, 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = _calculator.Calculate(customer, 100);

        Assert.Equal(105, result);
    }

    [Fact]
    public void Unknown_customer_type_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Other" };

        var result = _calculator.Calculate(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Employee_customer_gets_fifteen_percent_off_before_vat()
    {
        var services = new ServiceCollection();
        services.AddPricingRules();
        services.AddSingleton<PricingCalculator>();
        using var provider = services.BuildServiceProvider();
        var calculator = provider.GetRequiredService<PricingCalculator>();
        var customer = new Customer { Type = "Anställd" };

        var result = calculator.Calculate(customer, 100);

        Assert.Equal(106.25, result);
    }
}
