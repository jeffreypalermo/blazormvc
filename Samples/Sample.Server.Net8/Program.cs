using Palermo.BlazorMvc;
using Sample.Server.Net8;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IUiBus, MvcBus>();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<AppController>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
