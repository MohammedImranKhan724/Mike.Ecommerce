using Basket.API.Data;
using Basket.API.Exceptions;
using Basket.API.Models;
using BuildingBlocks.CQRS;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;

public record GetBasketResult(ShoppingCart Cart);

public class GetBasketQueryHandler(IBasketRepository repository) : IQueryHandler<GetBasketQuery, GetBasketResult>
{
    public async Task<GetBasketResult> Handle(GetBasketQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var cart = await repository.GetBasketAsync(query.UserName, cancellationToken);
            return new GetBasketResult(cart);
        }
        catch (BasketNotFoundException)
        {
            return new GetBasketResult(new ShoppingCart(query.UserName));
        }
    }
}
