using Refit;
using Shopping.Web.Models;

namespace Shopping.Web.Services;

public interface ICatalogApiService
{
    [Get("/catalog-service/products")]
    Task<PaginatedResult<ProductModel>> GetProductsAsync(int pageIndex = 0, int pageSize = 12);

    [Get("/catalog-service/products/{id}")]
    Task<ProductModel> GetProductByIdAsync(Guid id);

    [Get("/catalog-service/categories")]
    Task<List<CategoryModel>> GetCategoriesAsync();

    [Get("/catalog-service/products/{productId}/reviews")]
    Task<PaginatedResult<ReviewModel>> GetReviewsByProductAsync(Guid productId, int pageIndex = 0, int pageSize = 10);

    [Post("/catalog-service/products/{productId}/reviews")]
    Task<CreateReviewResponse> CreateReviewAsync(Guid productId, [Body] CreateReviewRequest request);

    [Delete("/catalog-service/products/{productId}/reviews/{reviewId}")]
    Task DeleteReviewAsync(Guid productId, Guid reviewId);
}
