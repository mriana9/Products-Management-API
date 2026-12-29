using ProductsApi.Models;

namespace ProductsApi.Services;

public interface ITokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
}