using Admin.Web.Models;
using Refit;

namespace Admin.Web.Services;

public interface IOrderingApiService
{
    [Get("/ordering-service/orders")]
    Task<PaginatedResult<OrderModel>> GetOrdersAsync(int pageIndex = 0, int pageSize = 20);

    [Put("/ordering-service/orders/{id}/status")]
    Task<UpdateOrderStatusResponse> UpdateOrderStatusAsync(Guid id, [Body] UpdateOrderStatusRequest request);
}
