using System.Security.Claims;
using Bruktborsen.Contracts;
using Bruktborsen.Web.Models;
using Microsoft.AspNetCore.Components.Authorization;
namespace Bruktborsen.Web.Services;
public sealed class MarketplaceService(ApiGateway api, AuthenticationStateProvider authentication)
{
    private async Task<ClaimsPrincipal> UserAsync()
    {
        var user = (await authentication.GetAuthenticationStateAsync()).User;
        if (user.Identity?.IsAuthenticated != true) throw new ApiException("Logg inn for å fortsette.", 401);
        return user;
    }
    public async Task<List<OfferDto>> MyOffersAsync() => await api.GetAsync<List<OfferDto>>("api/offers/my", await UserAsync());
    public async Task<List<ReceivedOfferGroup>> ReceivedAsync(int? listingId = null)
    {
        var user = await UserAsync();
        var listings = await api.GetAsync<List<ListingDto>>("api/listings/my", user);
        if (listingId is not null)
        {
            if (!listings.Any(x => x.Id == listingId)) throw new ApiException("Annonsen finnes ikke blant dine egne annonser.", 403);
            listings = listings.Where(x => x.Id == listingId).ToList();
        }
        var groups = new List<ReceivedOfferGroup>();
        foreach (var listing in listings.Where(x => x.OfferCount > 0 || listingId is not null))
        {
            var offers = await api.GetAsync<List<OfferDto>>($"api/listings/{listing.Id}/offers", user);
            if (offers.Count > 0 || listingId is not null) groups.Add(new() { ListingId = listing.Id, Title = listing.Title, Status = listing.Status, Offers = offers });
        }
        return groups.OrderByDescending(x => x.Offers.Any(o => o.Status == OfferStatus.Pending)).ThenByDescending(x => x.Offers.Select(o => o.CreatedDate).DefaultIfEmpty(DateTime.MinValue).Max()).ToList();
    }
    public async Task<OfferDto> PlaceAsync(int listingId, decimal amount) =>
        await api.WriteAsync<OfferDto>(HttpMethod.Post, $"api/listings/{listingId}/offers", new { Amount = amount }, await UserAsync());
    public async Task<OfferDto> ActAsync(int id, string action)
    {
        if (action is not ("accept" or "reject" or "withdraw")) throw new ArgumentOutOfRangeException(nameof(action));
        return await api.WriteAsync<OfferDto>(HttpMethod.Post, $"api/offers/{id}/{action}", null, await UserAsync());
    }
    public Task<List<CategoryDto>> CategoriesAsync() => api.GetAsync<List<CategoryDto>>("api/categories");
    public async Task SaveCategoryAsync(int? id, string name)
    {
        if (id is null) await api.WriteAsync<CategoryDto>(HttpMethod.Post, "api/categories", new { Name = name.Trim() }, await UserAsync());
        else await api.WriteAsync<object>(HttpMethod.Put, $"api/categories/{id}", new { Name = name.Trim() }, await UserAsync());
    }
    public async Task DeleteCategoryAsync(int id) => await api.WriteAsync<object>(HttpMethod.Delete, $"api/categories/{id}", null, await UserAsync());
}
