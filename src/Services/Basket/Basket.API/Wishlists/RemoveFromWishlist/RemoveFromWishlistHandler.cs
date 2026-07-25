using Basket.API.Models;
using BuildingBlocks.CQRS;
using Marten;

namespace Basket.API.Wishlists.RemoveFromWishlist;

public record RemoveFromWishlistCommand(string UserName, Guid ProductId) : ICommand<RemoveFromWishlistResult>;

public record RemoveFromWishlistResult(bool IsSuccess);

public class RemoveFromWishlistCommandHandler(IDocumentSession session) : ICommandHandler<RemoveFromWishlistCommand, RemoveFromWishlistResult>
{
    public async Task<RemoveFromWishlistResult> Handle(RemoveFromWishlistCommand command, CancellationToken cancellationToken)
    {
        var wishlist = await session.LoadAsync<Wishlist>(command.UserName, cancellationToken);

        if (wishlist is not null)
        {
            wishlist.Items.RemoveAll(i => i.ProductId == command.ProductId);
            session.Store(wishlist);
            await session.SaveChangesAsync(cancellationToken);
        }

        return new RemoveFromWishlistResult(true);
    }
}
