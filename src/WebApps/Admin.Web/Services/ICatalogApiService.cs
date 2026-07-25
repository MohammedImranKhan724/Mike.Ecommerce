using Admin.Web.Models;
using Refit;

namespace Admin.Web.Services;

public interface ICatalogApiService
{
    [Get("/catalog-service/products")]
    Task<PaginatedResult<ProductModel>> GetProductsAsync(int pageIndex = 0, int pageSize = 20);

    [Get("/catalog-service/products/{id}")]
    Task<ProductModel> GetProductByIdAsync(Guid id);

    [Post("/catalog-service/products")]
    Task<CreateProductResponse> CreateProductAsync([Body] CreateProductRequest request);

    [Put("/catalog-service/products/{id}")]
    Task<ProductWriteResult> UpdateProductAsync(Guid id, [Body] UpdateProductRequest request);

    [Delete("/catalog-service/products/{id}")]
    Task<ProductWriteResult> DeleteProductAsync(Guid id);

    [Get("/catalog-service/categories")]
    Task<List<CategoryModel>> GetCategoriesAsync();

    [Post("/catalog-service/categories")]
    Task<CreateCategoryResponse> CreateCategoryAsync([Body] CreateCategoryRequest request);

    [Put("/catalog-service/categories/{id}")]
    Task<CategoryWriteResult> UpdateCategoryAsync(Guid id, [Body] UpdateCategoryRequest request);

    [Delete("/catalog-service/categories/{id}")]
    Task<CategoryWriteResult> DeleteCategoryAsync(Guid id);
}
