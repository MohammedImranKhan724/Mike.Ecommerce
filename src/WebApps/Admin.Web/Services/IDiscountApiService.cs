using Admin.Web.Models;
using Refit;

namespace Admin.Web.Services;

public interface IDiscountApiService
{
    [Get("/discount-service/promo-codes")]
    Task<List<PromoCodeModel>> GetPromoCodesAsync();

    [Post("/discount-service/promo-codes")]
    Task<PromoCodeModel> CreatePromoCodeAsync([Body] CreatePromoCodeRequest request);

    [Put("/discount-service/promo-codes/{id}")]
    Task<PromoCodeModel> UpdatePromoCodeAsync(int id, [Body] UpdatePromoCodeRequest request);

    [Delete("/discount-service/promo-codes/{id}")]
    Task DeletePromoCodeAsync(int id);
}
