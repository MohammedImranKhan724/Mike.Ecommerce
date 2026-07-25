using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Wishlist;

[Authorize]
public class IndexModel(IBasketApiService basketApiService) : PageModel
{
    public List<WishlistItemModel> Items { get; set; } = [];

    public async Task OnGetAsync()
    {
        var wishlist = await basketApiService.GetWishlistAsync();
        Items = wishlist.Items.OrderByDescending(i => i.AddedAtUtc).ToList();
    }

    public async Task<IActionResult> OnPostRemoveAsync(Guid productId)
    {
        await basketApiService.RemoveFromWishlistAsync(productId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostMoveToCartAsync(Guid productId, string productName, decimal price)
    {
        var basket = await basketApiService.GetBasketAsync();

        var existingItem = basket.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            existingItem.Quantity++;
        }
        else
        {
            basket.Items.Add(new ShoppingCartItemModel
            {
                ProductId = productId,
                ProductName = productName,
                Price = price,
                Quantity = 1
            });
        }

        await basketApiService.StoreBasketAsync(new StoreBasketRequest(basket.Items));
        await basketApiService.RemoveFromWishlistAsync(productId);

        TempData["StatusMessage"] = $"{productName} moved to your cart.";
        return RedirectToPage();
    }
}
