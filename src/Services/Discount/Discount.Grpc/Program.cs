using BuildingBlocks.Auth;
using BuildingBlocks.Observability;
using Discount.Grpc.Data;
using Discount.Grpc.Endpoints;
using Discount.Grpc.Services;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("discount-grpc");

builder.Services.AddGrpc();

builder.Services.AddDbContext<DiscountContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Database")));

// Only needed for the admin PromoCode HTTP surface below — the gRPC service itself (consumed
// in-process by Basket.API) has never needed auth since it's not reachable outside the Docker network.
builder.Services.AddSharedJwtAuthentication(builder.Configuration);

builder.Services
    .AddHealthChecks()
    .AddSqlite(builder.Configuration.GetConnectionString("Database")!);

var app = builder.Build();

await app.UseMigrationAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<DiscountService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");
app.MapPromoCodeEndpoints();

app.UseObservability();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();
