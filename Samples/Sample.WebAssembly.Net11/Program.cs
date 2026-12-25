using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Palermo.BlazorMvc;
using Sample.Shared.Shared;
using Sample.WebAssembly.Net11;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// The UI bus is scoped per client app instance.
builder.Services.AddScoped<IUiBus, MvcBus>();

builder.RootComponents.Add<AppController>("#app");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

await builder.Build().RunAsync();
