using Blazored.Toast;
using ExpenseTracker.BlazorUI.Services;
using ExpenseTrackerfrontend.Components;
using ExpenseTrackerfrontend.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add authentication support for Blazor
builder.Services.AddAuthenticationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());

// Register your AuthService
builder.Services.AddScoped<IAuthService, AuthServicecs>();
builder.Services.AddScoped<IExpense, ExpenseService>();
builder.Services.AddBlazoredToast();

// Configure HttpClient to talk to your backend API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5078/") // backend API
});
builder.Services.AddServerSideBlazor().AddCircuitOptions(options =>
{
    options.DetailedErrors = true;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ Authentication comes BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

// ✅ antiforgery after auth
app.UseAntiforgery();

// Map your Blazor components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

