using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Refit;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Products;

public class DetailsModel(ICatalogApiService catalogApiService, IBasketApiService basketApiService) : PageModel
{
    private const int ReviewPageSize = 10;

    public ProductModel Product { get; set; } = default!;
    public List<ReviewModel> Reviews { get; set; } = [];
    public int ReviewsTotalPages { get; set; }
    public int ReviewsPageIndex { get; set; }
    public bool HasReviewed { get; set; }
    public bool IsInWishlist { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id, int reviewPage = 0)
    {
        try
        {
            Product = await catalogApiService.GetProductByIdAsync(id);
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        var reviews = await catalogApiService.GetReviewsByProductAsync(id, reviewPage, ReviewPageSize);
        Reviews = reviews.Data;
        ReviewsPageIndex = reviews.PageIndex;
        ReviewsTotalPages = Math.Max(1, (int)Math.Ceiling(reviews.Count / (double)ReviewPageSize));

        if (User.Identity?.IsAuthenticated == true)
        {
            var customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            HasReviewed = Reviews.Any(r => r.CustomerId == customerId);

            var wishlist = await basketApiService.GetWishlistAsync();
            IsInWishlist = wishlist.Items.Any(i => i.ProductId == id);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId, string productName, decimal price)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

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

        return new JsonResult(new { count = basket.Items.Sum(i => i.Quantity) });
    }

    public async Task<IActionResult> OnPostAddReviewAsync(Guid id, int rating, string? comment)
    {
        try
        {
            await catalogApiService.CreateReviewAsync(id, new CreateReviewRequest(rating, comment));
            StatusMessage = "Thanks for your review!";
        }
        catch (ApiException ex)
        {
            ErrorMessage = await ex.GetUserMessageAsync();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostToggleWishlistAsync(Guid productId, string productName, decimal price)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        var wishlist = await basketApiService.GetWishlistAsync();
        var inWishlist = wishlist.Items.Any(i => i.ProductId == productId);

        if (inWishlist)
        {
            await basketApiService.RemoveFromWishlistAsync(productId);
        }
        else
        {
            await basketApiService.AddToWishlistAsync(new AddToWishlistRequest(productId, productName, price));
        }

        return new JsonResult(new { inWishlist = !inWishlist });
    }
}
