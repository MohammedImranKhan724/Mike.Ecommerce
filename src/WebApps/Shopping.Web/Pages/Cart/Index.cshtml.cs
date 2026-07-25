using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Cart;

[Authorize]
public class IndexModel(IBasketApiService basketApiService) : PageModel
{
    public ShoppingCartModel Cart { get; set; } = new();

    public async Task OnGetAsync()
    {
        Cart = await basketApiService.GetBasketAsync();
    }

    public async Task<IActionResult> OnPostUpdateQuantityAsync(Guid productId, int quantity)
    {
        var cart = await basketApiService.GetBasketAsync();
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

        if (item is not null)
        {
            if (quantity <= 0)
            {
                cart.Items.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }

            await SaveCartAsync(cart);
        }

        return new OkResult();
    }

    public async Task<IActionResult> OnPostRemoveAsync(Guid productId)
    {
        var cart = await basketApiService.GetBasketAsync();
        cart.Items.RemoveAll(i => i.ProductId == productId);

        await SaveCartAsync(cart);

        return new OkResult();
    }

    // Basket.API's StoreBasketCommandValidator requires a non-empty item list, so storing an
    // empty cart back (e.g. after removing the last item) would 400 — delete it instead.
    private async Task SaveCartAsync(ShoppingCartModel cart)
    {
        if (cart.Items.Count == 0)
        {
            await basketApiService.DeleteBasketAsync();
        }
        else
        {
            await basketApiService.StoreBasketAsync(new StoreBasketRequest(cart.Items));
        }
    }
}
