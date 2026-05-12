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

builder.Services.AddScoped<AdminBaseService>();
builder.Services.AddScoped<ProductsService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ModalService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProductClientService>();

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
