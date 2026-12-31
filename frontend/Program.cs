
using frontend.src.Components;
using frontend.src.Services;
using frontend.src.Services.Auth;
using frontend.src.Services.Churches;
using frontend.src.Services.Dashboard;
using frontend.src.Services.Users;
using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// MudBlazor
builder.Services.AddMudServices();
builder.Services.AddControllersWithViews();

// API configuration
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? "http://localhost:5094/";

// API HTTP client
builder.Services.AddHttpClient<ChurchRegistrationService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddHttpClient<ApiAuthenticationClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddHttpClient("CJ CMS API", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddScoped<AuthenticatedApiClient>();
builder.Services.AddScoped<PlatformDashboardService>();
builder.Services.AddScoped<PendingChurchesService>();
builder.Services.AddScoped<ChurchesService>();
builder.Services.AddScoped<UsersService>();

// Distributed cache
// Development implementation; production will use shared Redis.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddDataProtection();

builder.Services.AddScoped<
    IApiAuthenticationSessionStore,
    ApiAuthenticationSessionStore>();
builder.Services.AddScoped<CurrentUserSessionService>();

// Server-side session storage
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".CJ.CMS.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

    options.IdleTimeout = TimeSpan.FromHours(8);
});

// Cookie authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".CJ.CMS.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// Blazor
builder.Services.AddCascadingAuthenticationState();

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
