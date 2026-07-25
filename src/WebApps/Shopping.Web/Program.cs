using BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Refit;
using Shopping.Web.Services;
using System.Globalization;

// Containers have no OS locale configured, so the ambient culture falls back to Invariant
// (whose currency symbol is the generic "¤") — pin en-IN so ToString("C") renders "₹" everywhere.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-IN");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-IN");

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("shopping-web");

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// Without this, keys are generated in-memory per container and every open session's auth +
// antiforgery cookies silently fail to decrypt (and the user gets logged out) on every restart.
var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrEmpty(dataProtectionKeysPath))
{
    builder.Services.AddDataProtection()
        .SetApplicationName("Mike.Ecommerce.ShoppingWeb")
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath));
}

// jQuery sends the token via this header on AJAX POSTs (see wwwroot/js/site.js) since those
// requests are JSON, not form-encoded, so the usual hidden-field convention doesn't apply.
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

builder.Services.AddAuthorization();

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

builder.Services.AddRefitClient<IBasketApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

builder.Services.AddRefitClient<IOrderingApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<GatewayAuthorizationHandler>();

builder.Services.AddRefitClient<ISearchApiService>(refitSettings)
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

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

// Lightweight endpoint the layout's jQuery polls on load to populate the cart badge —
// cross-cutting concern that doesn't belong to any single Razor Page.
app.MapGet("/api/cart-count", async (HttpContext ctx, IBasketApiService basketApiService) =>
{
    if (ctx.User.Identity?.IsAuthenticated != true)
    {
        return Results.Ok(new { count = 0 });
    }

    var cart = await basketApiService.GetBasketAsync();
    return Results.Ok(new { count = cart.Items.Sum(i => i.Quantity) });
});

app.Run();
