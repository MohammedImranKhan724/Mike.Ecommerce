using BuildingBlocks.Auth.Constants;
using Discount.Grpc.Data;
using Discount.Grpc.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Endpoints;

public record PromoCodeResponse(int Id, string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime ExpiresAtUtc, int MaxUses, int TimesUsed, bool IsActive);

public record CreatePromoCodeRequest(string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime ExpiresAtUtc, int MaxUses, bool IsActive);

public record UpdatePromoCodeRequest(string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime ExpiresAtUtc, int MaxUses, bool IsActive);

// Plain minimal-API endpoints, not routed through the gRPC contract — that contract exists only
// for Basket.API's runtime ValidatePromoCode call, not for admin CRUD, so there's no need for
// Carter/MediatR ceremony here either.
public static class PromoCodeEndpoints
{
    public static void MapPromoCodeEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/promo-codes")
            .RequireAuthorization(Permissions.DiscountManage)
            .WithTags("PromoCodes");

        group.MapGet("/", async (DiscountContext dbContext) =>
        {
            var promoCodes = await dbContext.PromoCodes.OrderBy(p => p.Code).ToListAsync();
            return Results.Ok(promoCodes.Select(ToResponse));
        });

        group.MapPost("/", async (CreatePromoCodeRequest request, DiscountContext dbContext) =>
        {
            if (!Enum.TryParse<PromoCodeType>(request.Type, ignoreCase: true, out var type))
            {
                return Results.BadRequest(new { message = $"'{request.Type}' is not a valid promo code type. Use 'Percent' or 'Flat'." });
            }

            var code = request.Code.Trim().ToUpperInvariant();

            if (await dbContext.PromoCodes.AnyAsync(p => p.Code == code))
            {
                return Results.BadRequest(new { message = $"A promo code '{code}' already exists." });
            }

            var promoCode = new PromoCode
            {
                Code = code,
                Type = type,
                Value = request.Value,
                MinOrderAmount = request.MinOrderAmount,
                ExpiresAtUtc = request.ExpiresAtUtc,
                MaxUses = request.MaxUses,
                IsActive = request.IsActive
            };

            dbContext.PromoCodes.Add(promoCode);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/promo-codes/{promoCode.Id}", ToResponse(promoCode));
        });

        group.MapPut("/{id:int}", async (int id, UpdatePromoCodeRequest request, DiscountContext dbContext) =>
        {
            var promoCode = await dbContext.PromoCodes.FindAsync(id);
            if (promoCode is null)
            {
                return Results.NotFound();
            }

            if (!Enum.TryParse<PromoCodeType>(request.Type, ignoreCase: true, out var type))
            {
                return Results.BadRequest(new { message = $"'{request.Type}' is not a valid promo code type. Use 'Percent' or 'Flat'." });
            }

            promoCode.Code = request.Code.Trim().ToUpperInvariant();
            promoCode.Type = type;
            promoCode.Value = request.Value;
            promoCode.MinOrderAmount = request.MinOrderAmount;
            promoCode.ExpiresAtUtc = request.ExpiresAtUtc;
            promoCode.MaxUses = request.MaxUses;
            promoCode.IsActive = request.IsActive;

            await dbContext.SaveChangesAsync();

            return Results.Ok(ToResponse(promoCode));
        });

        group.MapDelete("/{id:int}", async (int id, DiscountContext dbContext) =>
        {
            var promoCode = await dbContext.PromoCodes.FindAsync(id);
            if (promoCode is null)
            {
                return Results.NotFound();
            }

            dbContext.PromoCodes.Remove(promoCode);
            await dbContext.SaveChangesAsync();

            return Results.Ok(new { success = true });
        });
    }

    private static PromoCodeResponse ToResponse(PromoCode p) =>
        new(p.Id, p.Code, p.Type.ToString(), p.Value, p.MinOrderAmount, p.ExpiresAtUtc, p.MaxUses, p.TimesUsed, p.IsActive);
}
