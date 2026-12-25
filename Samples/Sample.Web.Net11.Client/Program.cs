using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Palermo.BlazorMvc;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// The UI bus for the WebAssembly side. After the Auto hand-off, controllers are
// activated from this client container, so the bus must be registered here too.
builder.Services.AddScoped<IUiBus, MvcBus>();

await builder.Build().RunAsync();
