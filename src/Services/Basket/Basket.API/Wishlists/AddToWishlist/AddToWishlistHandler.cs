using Basket.API.Models;
using BuildingBlocks.CQRS;
using Marten;

namespace Basket.API.Wishlists.AddToWishlist;

public record AddToWishlistCommand(string UserName, Guid ProductId, string ProductName, decimal Price) : ICommand<AddToWishlistResult>;

public record AddToWishlistResult(Wishlist Wishlist);

public class AddToWishlistCommandHandler(IDocumentSession session) : ICommandHandler<AddToWishlistCommand, AddToWishlistResult>
{
    public async Task<AddToWishlistResult> Handle(AddToWishlistCommand command, CancellationToken cancellationToken)
    {
        var wishlist = await session.LoadAsync<Wishlist>(command.UserName, cancellationToken)
            ?? new Wishlist(command.UserName);

        if (!wishlist.Items.Any(i => i.ProductId == command.ProductId))
        {
            wishlist.Items.Add(new WishlistItem
            {
                ProductId = command.ProductId,
                ProductName = command.ProductName,
                Price = command.Price
            });
        }

        session.Store(wishlist);
        await session.SaveChangesAsync(cancellationToken);

        return new AddToWishlistResult(wishlist);
    }
}
