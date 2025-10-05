using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Questions.Blazor;
using Questions.Blazor.Infrastructure;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => 
    new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5228"),
        DefaultRequestHeaders = { { "credentials", "include" } }
    });
builder.Services.AddServices(builder.Configuration);


await builder.Build().RunAsync();