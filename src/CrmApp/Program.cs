using CrmApp;
using CrmApp.Components;
using CrmApp.PricingRules;
using CrmApp.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<CrmService>();
builder.Services.AddScoped<ICrmService>(sp => sp.GetRequiredService<CrmService>());
builder.Services.AddScoped<ICustomerReader>(sp => sp.GetRequiredService<CrmService>());
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddSingleton<ICustomerRepository>(new InMemoryCustomerRepository(SampleData.Customers()));
builder.Services.AddSingleton<INoteRepository>(new InMemoryNoteRepository(SampleData.Notes()));
builder.Services.AddSingleton<IPricingRule, StandardPricingRule>();
builder.Services.AddSingleton<IPricingRule, PremiumPricingRule>();
builder.Services.AddSingleton<IPricingRule, VipPricingRule>();
builder.Services.AddSingleton<PricingCalculator>();
builder.Services.AddSingleton<CustomerCsvExporter>();
builder.Services.AddSingleton<CustomerStatsCalculator>();
builder.Services.AddSingleton(new WelcomeMailSender(Console.Out));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
