using Basket.API.Data;
using Basket.API.Dtos;
using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Messaging.Events;
using Discount.Grpc;
using FluentValidation;
using Mapster;
using MassTransit;

namespace Basket.API.Basket.CheckoutBasket;

public record CheckoutBasketCommand(string UserName, BasketCheckoutDto CheckoutDto) : ICommand<CheckoutBasketResult>;

public record CheckoutBasketResult(bool IsSuccess);

public class CheckoutBasketCommandValidator : AbstractValidator<CheckoutBasketCommand>
{
    public CheckoutBasketCommandValidator()
    {
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.CheckoutDto).NotNull();
        RuleFor(x => x.CheckoutDto.CustomerId).NotEmpty();
    }
}

public class CheckoutBasketCommandHandler(
    IBasketRepository repository,
    IPublishEndpoint publishEndpoint,
    DiscountProtoService.DiscountProtoServiceClient discountClient)
    : ICommandHandler<CheckoutBasketCommand, CheckoutBasketResult>
{
    public async Task<CheckoutBasketResult> Handle(CheckoutBasketCommand command, CancellationToken cancellationToken)
    {
        var basket = await repository.GetBasketAsync(command.UserName, cancellationToken);

        // Deliberately separate from StoreBasketHandler's per-product Coupon deduction, which
        // applies continuously as the cart changes — a promo code is validated (and redeemed)
        // once, here, at the actual checkout transaction.
        var discountAmount = 0m;
        if (!string.IsNullOrWhiteSpace(command.CheckoutDto.PromoCode))
        {
            var validation = await discountClient.ValidatePromoCodeAsync(
                new ValidatePromoCodeRequest { Code = command.CheckoutDto.PromoCode, OrderSubtotal = (double)basket.TotalPrice },
                cancellationToken: cancellationToken);

            if (!validation.IsValid)
            {
                throw new BadRequestException(validation.ErrorMessage);
            }

            discountAmount = (decimal)validation.DiscountAmount;
        }

        var checkoutEvent = command.CheckoutDto.Adapt<BasketCheckoutedEvent>() with
        {
            UserName = basket.UserName,
            TotalPrice = basket.TotalPrice - discountAmount,
            DiscountAmount = discountAmount,
            Items = basket.Items
                .Select(item => new BasketCheckoutItem(item.ProductId, item.ProductName, item.Quantity, item.Price))
                .ToList()
        };

        await publishEndpoint.Publish(checkoutEvent, cancellationToken);

        await repository.DeleteBasketAsync(basket.UserName, cancellationToken);

        return new CheckoutBasketResult(true);
    }
}
