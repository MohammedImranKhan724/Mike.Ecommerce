using Refit;
using Shopping.Web.Models;

namespace Shopping.Web.Services;

public interface ISearchApiService
{
    [Get("/search-service/search/products")]
    Task<List<ProductDocumentModel>> SearchAsync(string? q = null, string? category = null, string? brand = null, decimal? minPrice = null, decimal? maxPrice = null);
}
