using Microsoft.Extensions.Logging.Abstractions;
using Palermo.BlazorMvc;
using Sample.InteractiveAuto.Client.Pages;
using Sample.InteractiveAuto.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUiBus>(_ => new MvcBus(NullLogger<MvcBus>.Instance));
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Sample.InteractiveAuto.Client._Imports).Assembly);

app.Run();
