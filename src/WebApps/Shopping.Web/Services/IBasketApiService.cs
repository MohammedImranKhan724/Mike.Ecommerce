using Refit;
using Shopping.Web.Models;

namespace Shopping.Web.Services;

public interface IBasketApiService
{
    [Get("/basket-service/basket")]
    Task<ShoppingCartModel> GetBasketAsync();

    [Post("/basket-service/basket")]
    Task<StoreBasketResult> StoreBasketAsync([Body] StoreBasketRequest request);

    [Delete("/basket-service/basket")]
    Task DeleteBasketAsync();

    [Post("/basket-service/basket/checkout")]
    Task<CheckoutBasketResult> CheckoutAsync([Body] BasketCheckoutRequest request);

    [Get("/basket-service/wishlist")]
    Task<WishlistModel> GetWishlistAsync();

    [Post("/basket-service/wishlist/items")]
    Task<WishlistModel> AddToWishlistAsync([Body] AddToWishlistRequest request);

    [Delete("/basket-service/wishlist/items/{productId}")]
    Task RemoveFromWishlistAsync(Guid productId);
}
