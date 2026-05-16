using System.Reflection;
using BlazorBootstrap;
using SultanHome.BlazorUI.Components;
using SultanHome.BlazorUI.Services;
using SultanHome.BlazorUI.Services.Admin;
using SultanHome.BlazorUI.Services.Client;
using SultanHome.BlazorUI.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient("api", options =>
{
    options.BaseAddress = new Uri("https://localhost:44320/api/");
});

var assembly = Assembly.GetExecutingAssembly();

var adminServices = assembly.GetTypes()
    .Where(t => t.Namespace == "SultanHome.BlazorUI.Services.Admin" && t.IsClass && !t.IsAbstract);

var clientServices = assembly.GetTypes()
    .Where(t => t.Namespace == "SultanHome.BlazorUI.Services.Client" && t.IsClass && !t.IsAbstract);

var inlineServices = assembly.GetTypes()
    .Where(t => t.Namespace == "SultanHome.BlazorUI.Services" && t.IsClass && !t.IsAbstract);

IEnumerable<Type> concatTypes = adminServices.Concat(clientServices);
concatTypes= concatTypes.Concat(inlineServices);

foreach (var service in concatTypes)
{
    builder.Services.AddScoped(service);
}

builder.Services.AddScoped<ModalService>();
builder.Services.AddScoped<ToastService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
