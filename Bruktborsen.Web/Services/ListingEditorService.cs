using Bruktborsen.Contracts;
using Microsoft.AspNetCore.Components.Authorization;
namespace Bruktborsen.Web.Services;
public sealed class ListingEditorService(ApiGateway api, AuthenticationStateProvider authentication, IHttpContextAccessor context) : IListingEditorClient
{
    private async Task<System.Security.Claims.ClaimsPrincipal> UserAsync() => context.HttpContext?.User ?? (await authentication.GetAuthenticationStateAsync()).User;
    public async Task<EditorData> LoadAsync(int? id)
    {
        var user = (await UserAsync());
        if (user.Identity?.IsAuthenticated != true) throw new ListingClientException("Logg inn for å behandle annonsen.");
        try
        {
            var data = new EditorData { Categories = await api.GetAsync<List<CategoryDto>>("api/categories") };
            if (id is not null)
            {
                var own = await api.GetAsync<List<ListingDto>>("api/listings/my", user);
                var item = own.FirstOrDefault(x => x.Id == id);
                if (item is null) throw new ListingClientException("Annonsen finnes ikke blant dine annonser.");
                if (item.Status != ListingStatus.Active) throw new ListingClientException("Bare aktive annonser kan endres.");
                data.Model = new ListingEditorModel { Title = item.Title, Description = item.Description, Price = item.Price,
                    OriginalPrice = item.OriginalPrice, CategoryId = item.CategoryId, Condition = item.Condition };
                try { data.Suggestion = await SuggestAsync(item.CategoryId, item.Condition); }
                catch (ListingClientException ex) { data.SuggestionError = ex.Message; }
            }
            return data;
        }
        catch (ApiException ex) { throw new ListingClientException(ex.Message); }
    }
    public async Task<PriceSuggestionDto> SuggestAsync(int categoryId, Condition condition)
    {
        try { return await api.GetAsync<PriceSuggestionDto>($"api/analytics/price-suggestion?categoryId={categoryId}&condition={(int)condition}", (await UserAsync())); }
        catch (ApiException ex) { throw new ListingClientException(ex.Message); }
    }
    public async Task<int> SaveAsync(int? id, ListingEditorModel model)
    {
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(model, new(model), results, true))
            throw new ListingClientException(string.Join(" ", results.Select(x => x.ErrorMessage)));
        var user = (await UserAsync());
        string? imageUrl = null;
        if (id is not null)
        {
            try
            {
                var own = await api.GetAsync<List<ListingDto>>("api/listings/my", user);
                var existing = own.FirstOrDefault(x => x.Id == id && x.Status == ListingStatus.Active);
                if (existing is null) throw new ListingClientException("Bare dine egne aktive annonser kan endres.");
                imageUrl = existing.ImageUrl;
            }
            catch (ApiException ex) { throw new ListingClientException(ex.Message); }
        }
        var payload = new { model.Title, model.Description, model.Price, model.OriginalPrice, Condition = model.Condition!.Value, model.CategoryId, ImageUrl = imageUrl };
        try
        {
            if (id is null) return (await api.WriteAsync<ListingDto>(HttpMethod.Post, "api/listings", payload, user)).Id;
            await api.WriteAsync<object>(HttpMethod.Put, $"api/listings/{id}", payload, user);
            return id.Value;
        }
        catch (ApiException ex) { throw new ListingClientException(ex.Message); }
    }
}
