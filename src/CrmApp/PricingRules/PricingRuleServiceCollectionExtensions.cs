namespace CrmApp.PricingRules;

public static class PricingRuleServiceCollectionExtensions
{
    public static IServiceCollection AddPricingRules(this IServiceCollection services)
    {
        var ruleTypes = typeof(IPricingRule).Assembly
            .GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && typeof(IPricingRule).IsAssignableFrom(type));

        foreach (var ruleType in ruleTypes)
        {
            services.AddSingleton(typeof(IPricingRule), ruleType);
        }

        return services;
    }
}
