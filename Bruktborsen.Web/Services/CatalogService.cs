using Bruktborsen.Contracts;
using Bruktborsen.Web.Models;
namespace Bruktborsen.Web.Services;
public sealed class CatalogService(ApiGateway api)
{
    public Task<List<CategoryDto>> CategoriesAsync() => api.GetAsync<List<CategoryDto>>("api/categories");
    public Task<List<ListingDto>> ListingsAsync(BrowseFilters filters) => api.GetAsync<List<ListingDto>>(filters.ApiPath());
    public Task<ListingDto> ListingAsync(int id) => api.GetAsync<ListingDto>($"api/listings/{id}");
    public Task<List<PriceChangeDto>> HistoryAsync(int id) => api.GetAsync<List<PriceChangeDto>>($"api/analytics/listings/{id}/price-history");
}
