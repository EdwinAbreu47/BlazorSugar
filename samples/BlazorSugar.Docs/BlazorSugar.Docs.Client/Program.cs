using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorSugar.Extensions;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddBlazorSugar();

await builder.Build().RunAsync();
