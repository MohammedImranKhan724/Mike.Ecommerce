using BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Refit;
using Admin.Web.Services;
using System.Globalization;

// Containers have no OS locale configured, so the ambient culture falls back to Invariant
// (whose currency symbol is the generic "¤") — pin en-IN so ToString("C") renders "₹" everywhere.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-IN");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-IN");

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("admin-web");

// The whole app is staff-only, so every page requires the Admin role by default — the
// opposite convention from Shopping.Web (which is anonymous-by-default with opt-in auth).
// The API/gateway layer's permission-claim system remains the real source of truth for what
// an admin can actually do; this is a UI-layer gate.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/", "AdminOnly");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Error");
});
builder.Services.AddHttpContextAccessor();

var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrEmpty(dataProtectionKeysPath))
{
    builder.Services.AddDataProtection()
        .SetApplicationName("Mike.Ecommerce.AdminWeb")
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath));
}

builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

builder.Services.AddTransient<GatewayAuthorizationHandler>();

var gatewayAddress = builder.Configuration["ApiSettings:GatewayAddress"] ?? "http://localhost:6004";
var refitSettings = new RefitSettings
{
    ContentSerializer = new SystemTextJsonContentSerializer(new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))
};

builder.Services.AddRefitClient<IIdentityApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

builder.Services.AddRefitClient<ICatalogApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

builder.Services.AddRefitClient<IOrderingApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

builder.Services.AddRefitClient<IInventoryApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

builder.Services.AddRefitClient<IDiscountApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseObservability();

app.MapRazorPages();

app.Run();
