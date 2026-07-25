using Admin.Web.Models;
using Refit;

namespace Admin.Web.Services;

public interface IIdentityApiService
{
    [Post("/identity-service/auth/login")]
    Task<AuthResponse> LoginAsync([Body] LoginRequest request);

    [Post("/identity-service/auth/refresh")]
    Task<AuthResponse> RefreshAsync([Body] RefreshTokenRequest request);

    [Post("/identity-service/auth/revoke")]
    Task RevokeAsync([Body] RefreshTokenRequest request);
}
