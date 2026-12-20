namespace CrmApp;

public class CustomerStatsCalculator
{
    public string Calculate(IEnumerable<Customer> customers)
    {
        int activeCustomerCount = 0, leadCustomerCount = 0, lostCustomerCount = 0;
        double activeDealValueSum = 0, leadDealValueSum = 0, lostDealValueSum = 0;

        foreach (var customer in customers)
        {
            if (customer.Status == "Active")
            {
                activeCustomerCount++;
                activeDealValueSum += customer.DealValue;
            }
            else if (customer.Status == "Lead")
            {
                leadCustomerCount++;
                leadDealValueSum += customer.DealValue;
            }
            else if (customer.Status == "Lost")
            {
                lostCustomerCount++;
                lostDealValueSum += customer.DealValue;
            }
        }

        string statsSummary = "";

        if (activeCustomerCount > 0)
        {
            statsSummary += "Active: " + activeCustomerCount + " st, snitt " + activeDealValueSum / activeCustomerCount + "\n";
        }

        if (leadCustomerCount > 0)
        {
            statsSummary += "Lead: " + leadCustomerCount + " st, snitt " + leadDealValueSum / leadCustomerCount + "\n";
        }

        if (lostCustomerCount > 0)
        {
            statsSummary += "Lost: " + lostCustomerCount + " st, snitt " + lostDealValueSum / lostCustomerCount + "\n";
        }

        return statsSummary;
    }
}
