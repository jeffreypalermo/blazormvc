using Palermo.BlazorMvc;
using Sample.Web.Net11.Components;

var builder = WebApplication.CreateBuilder(args);

// Unified Blazor Web App: server-side rendering + interactive Server + interactive WebAssembly.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// The UI bus for the server side (prerender + interactive server circuit).
builder.Services.AddScoped<IUiBus, MvcBus>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Sample.Web.Net11.Client.Routes).Assembly);

app.Run();

// Exposed for Microsoft.AspNetCore.Mvc.Testing's WebApplicationFactory<Program>.
public partial class Program { }
