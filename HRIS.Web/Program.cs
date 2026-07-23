using HRIS.Web;
using HRIS.Web.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddMudServices();

builder.Services
    .AddLocalStorageServices();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<HrisAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<HrisAuthStateProvider>());

builder.Services.AddTransient<AuthHeaderHandler>();

// Get API base address from configuration
var apiBaseAddress = builder.Configuration["ApiSettings:BaseAddress"] ?? "http://localhost:5294/api/";

builder.Services.AddHttpClient("AuthApiClient", client =>
{
    client.BaseAddress = new Uri(apiBaseAddress);
});

builder.Services.AddHttpClient("HRIS.API", client =>
{
    client.BaseAddress = new Uri(apiBaseAddress);
})
.AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("HRIS.API"));

await builder.Build().RunAsync();
