using Refit;
using Shopping.Web.Models;

namespace Shopping.Web.Services;

public interface IOrderingApiService
{
    [Get("/ordering-service/orders/customer/{customerId}")]
    Task<List<OrderModel>> GetOrdersByCustomerAsync(Guid customerId);
}
