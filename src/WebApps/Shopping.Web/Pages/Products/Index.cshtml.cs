using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Products;

public class IndexModel(ICatalogApiService catalogApiService, IBasketApiService basketApiService, ISearchApiService searchApiService) : PageModel
{
    private const int PageSize = 12;

    public List<ProductModel> Products { get; set; } = [];
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public string? Query { get; set; }
    public string? SelectedBrand { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public List<string> Categories => [.. Products.SelectMany(p => p.Category).Distinct().OrderBy(c => c)];
    public List<string> Brands => [.. Products.Select(p => p.Brand).Where(b => !string.IsNullOrWhiteSpace(b)).Distinct().OrderBy(b => b)];

    public async Task OnGetAsync(int pageIndex = 0, string? q = null, string? brand = null, decimal? minPrice = null, decimal? maxPrice = null)
    {
        Query = q;
        SelectedBrand = brand;
        MinPrice = minPrice;
        MaxPrice = maxPrice;

        var hasFacets = !string.IsNullOrWhiteSpace(q) || !string.IsNullOrWhiteSpace(brand) || minPrice.HasValue || maxPrice.HasValue;

        if (hasFacets)
        {
            // Elasticsearch-backed full-text + facet search — caps at 50 results with no
            // pagination, which is right for "search results" but wrong for paginated browsing,
            // so the plain unfiltered grid below still goes through Catalog directly.
            var results = await searchApiService.SearchAsync(q, category: null, brand: brand, minPrice: minPrice, maxPrice: maxPrice);
            Products = results.Select(r => new ProductModel
            {
                Id = r.ProductId,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Category = r.Category,
                ImageFile = r.ImageFile,
                Brand = r.Brand,
                ImageUrls = r.ImageUrls
            }).ToList();
            PageIndex = 0;
            TotalPages = 1;
            return;
        }

        var result = await catalogApiService.GetProductsAsync(pageIndex, PageSize);
        Products = result.Data;
        PageIndex = result.PageIndex;
        TotalPages = Math.Max(1, (int)Math.Ceiling(result.Count / (double)PageSize));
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
}
