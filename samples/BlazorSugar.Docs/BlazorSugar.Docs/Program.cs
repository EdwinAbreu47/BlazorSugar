using BlazorSugar.Docs.Client.Pages;
using BlazorSugar.Docs.Components;
using BlazorSugar.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddBlazorSugar();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapGet("/llms.txt", (IWebHostEnvironment env) =>
{
    var path = Path.Combine(env.WebRootPath ?? "wwwroot", "llms.txt");
    if (File.Exists(path))
    {
        return Results.File(path, "text/plain; charset=utf-8");
    }
    var fallback = Path.Combine(AppContext.BaseDirectory, "wwwroot", "llms.txt");
    if (File.Exists(fallback))
    {
        return Results.File(fallback, "text/plain; charset=utf-8");
    }
    return Results.NotFound();
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorSugar.Docs.Client._Imports).Assembly);

app.Run();
