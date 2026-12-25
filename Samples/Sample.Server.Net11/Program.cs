using Palermo.BlazorMvc;
using Sample.Shared.Shared;

var builder = WebApplication.CreateBuilder(args);

// The UI bus is scoped per Blazor circuit. MvcBus is the default in-memory implementation.
builder.Services.AddScoped<IUiBus, MvcBus>();

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

// Exposed so Microsoft.AspNetCore.Mvc.Testing's WebApplicationFactory<Program> can boot the app in-memory.
public partial class Program { }
