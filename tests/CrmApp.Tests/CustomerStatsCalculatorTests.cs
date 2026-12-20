namespace CrmApp.Tests;

public class CustomerStatsCalculatorTests
{
    [Fact]
    public void Calculate_returns_counts_and_average_deal_values_by_status()
    {
        var calculator = new CustomerStatsCalculator();
        var customers = new List<Customer>
        {
            new Customer { Status = "Active", DealValue = 100 },
            new Customer { Status = "Active", DealValue = 300 },
            new Customer { Status = "Lead", DealValue = 50 },
            new Customer { Status = "Lost", DealValue = 20 }
        };

        var result = calculator.Calculate(customers);

        Assert.Equal(
            "Active: 2 st, snitt 200\n" +
            "Lead: 1 st, snitt 50\n" +
            "Lost: 1 st, snitt 20\n",
            result);
    }
}
