using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SplitBill.Client;
using SplitBill.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var currentHost = new Uri(builder.HostEnvironment.BaseAddress).Host;
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]?.Replace("{host}", currentHost)
                 ?? builder.HostEnvironment.BaseAddress;
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
builder.Services.AddScoped<SplitBillApi>();

await builder.Build().RunAsync();