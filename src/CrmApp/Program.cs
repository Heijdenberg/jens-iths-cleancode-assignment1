using CrmApp;
using CrmApp.Components;
using CrmApp.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddSingleton<ICustomerRepository>(new InMemoryCustomerRepository(SampleData.Customers()));
builder.Services.AddSingleton<INoteRepository>(new InMemoryNoteRepository(SampleData.Notes()));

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
