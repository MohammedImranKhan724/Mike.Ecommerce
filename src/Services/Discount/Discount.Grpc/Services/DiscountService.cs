using Discount.Grpc.Data;
using Discount.Grpc.Models;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Discount.Grpc.Services;

public class DiscountService(DiscountContext dbContext, ILogger<DiscountService> logger)
    : DiscountProtoService.DiscountProtoServiceBase
{
    public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        var coupon = await dbContext.Coupons
            .FirstOrDefaultAsync(c => c.ProductName == request.ProductName);

        coupon ??= new Coupon { ProductName = request.ProductName, Description = "No Discount", Amount = 0 };

        logger.LogInformation("Discount retrieved for product {ProductName}", request.ProductName);

        return ToCouponModel(coupon);
    }

    public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        var coupon = ToCoupon(request.Coupon);

        dbContext.Coupons.Add(coupon);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Discount created for product {ProductName}", coupon.ProductName);

        return ToCouponModel(coupon);
    }

    public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var coupon = await dbContext.Coupons.FirstOrDefaultAsync(c => c.ProductName == request.Coupon.ProductName)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Coupon for product '{request.Coupon.ProductName}' not found."));

        coupon.ProductId = Guid.Parse(request.Coupon.ProductId);
        coupon.Description = request.Coupon.Description;
        coupon.Amount = request.Coupon.Amount;

        await dbContext.SaveChangesAsync();

        logger.LogInformation("Discount updated for product {ProductName}", coupon.ProductName);

        return ToCouponModel(coupon);
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        var coupon = await dbContext.Coupons.FirstOrDefaultAsync(c => c.ProductName == request.ProductName)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Coupon for product '{request.ProductName}' not found."));

        dbContext.Coupons.Remove(coupon);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Discount deleted for product {ProductName}", request.ProductName);

        return new DeleteDiscountResponse { Success = true };
    }

    public override async Task<PromoCodeValidationResult> ValidatePromoCode(ValidatePromoCodeRequest request, ServerCallContext context)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        var promoCode = await dbContext.PromoCodes.FirstOrDefaultAsync(p => p.Code == code);

        if (promoCode is null)
        {
            return new PromoCodeValidationResult { IsValid = false, ErrorMessage = $"Promo code '{request.Code}' was not found." };
        }

        if (!promoCode.IsActive)
        {
            return new PromoCodeValidationResult { IsValid = false, ErrorMessage = "This promo code is no longer active." };
        }

        if (promoCode.ExpiresAtUtc < DateTime.UtcNow)
        {
            return new PromoCodeValidationResult { IsValid = false, ErrorMessage = "This promo code has expired." };
        }

        if (promoCode.TimesUsed >= promoCode.MaxUses)
        {
            return new PromoCodeValidationResult { IsValid = false, ErrorMessage = "This promo code has reached its usage limit." };
        }

        var orderSubtotal = (decimal)request.OrderSubtotal;
        if (orderSubtotal < promoCode.MinOrderAmount)
        {
            return new PromoCodeValidationResult { IsValid = false, ErrorMessage = $"This promo code requires a minimum order of {promoCode.MinOrderAmount:C}." };
        }

        var discountAmount = promoCode.Type == PromoCodeType.Percent
            ? Math.Round(orderSubtotal * promoCode.Value / 100m, 2)
            : promoCode.Value;

        discountAmount = Math.Min(discountAmount, orderSubtotal);

        // Redeemed immediately — ValidatePromoCode is only ever called once, at real checkout
        // time (Basket.API's CheckoutBasketHandler), not from a separate live-preview endpoint.
        promoCode.TimesUsed++;
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Promo code {Code} validated and redeemed, discount {DiscountAmount}", promoCode.Code, discountAmount);

        return new PromoCodeValidationResult { IsValid = true, DiscountAmount = (double)discountAmount };
    }

    private static CouponModel ToCouponModel(Coupon coupon) => new()
    {
        ProductId = coupon.ProductId.ToString(),
        ProductName = coupon.ProductName,
        Description = coupon.Description,
        Amount = coupon.Amount
    };

    private static Coupon ToCoupon(CouponModel model) => new()
    {
        ProductId = Guid.Parse(model.ProductId),
        ProductName = model.ProductName,
        Description = model.Description,
        Amount = model.Amount
    };
}
