using Admin.Web.Models;
using Refit;

namespace Admin.Web.Services;

public interface IInventoryApiService
{
    [Get("/inventory-service/inventory")]
    Task<PaginatedResult<ProductStockModel>> GetAllStockAsync(int pageIndex = 0, int pageSize = 100);

    [Post("/inventory-service/inventory/{productId}/adjust")]
    Task<ProductStockModel> AdjustStockAsync(Guid productId, [Body] AdjustStockRequest request);
}
