using Blazored.SessionStorage;
using Frontend;
using Frontend.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7291/")
});

builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<WorkTaskService>();

await builder.Build().RunAsync();