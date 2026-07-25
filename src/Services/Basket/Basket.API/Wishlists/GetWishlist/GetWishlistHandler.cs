using Basket.API.Models;
using BuildingBlocks.CQRS;
using Marten;

namespace Basket.API.Wishlists.GetWishlist;

public record GetWishlistQuery(string UserName) : IQuery<GetWishlistResult>;

public record GetWishlistResult(Wishlist Wishlist);

public class GetWishlistQueryHandler(IDocumentSession session) : IQueryHandler<GetWishlistQuery, GetWishlistResult>
{
    public async Task<GetWishlistResult> Handle(GetWishlistQuery query, CancellationToken cancellationToken)
    {
        var wishlist = await session.LoadAsync<Wishlist>(query.UserName, cancellationToken)
            ?? new Wishlist(query.UserName);

        return new GetWishlistResult(wishlist);
    }
}
