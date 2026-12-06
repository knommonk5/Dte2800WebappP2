using Bruktborsen.Contracts;
using Microsoft.AspNetCore.Components.Authorization;
namespace Bruktborsen.Web.Services;
// Shared by the favourite buttons in one server scope/circuit.
public sealed class FavoriteState(ApiGateway api, AuthenticationStateProvider authentication)
{
    private Task<List<ListingDto>>? loading;
    public event Action<int, bool>? Changed;
    public void Seed(List<ListingDto> items) => loading ??= Task.FromResult(items.ToList());
    public async Task<List<ListingDto>> GetAsync()
    {
        if (loading is null) loading = LoadAsync();
        try { return await loading; }
        catch { loading = null; throw; }
    }
    private async Task<List<ListingDto>> LoadAsync() => await api.GetAsync<List<ListingDto>>("api/favorites", (await authentication.GetAuthenticationStateAsync()).User);
    public async Task<bool> ContainsAsync(int id) => (await GetAsync()).Any(x => x.Id == id);
    public async Task<bool> ToggleAsync(int id)
    {
        var items = await GetAsync();
        var wasSaved = items.Any(x => x.Id == id);
        var user = (await authentication.GetAuthenticationStateAsync()).User;
        try { await api.WriteAsync<object>(wasSaved ? HttpMethod.Delete : HttpMethod.Post, $"api/favorites/{id}", null, user); }
        catch (ApiException ex) when ((wasSaved && ex.StatusCode == 404) || (!wasSaved && ex.StatusCode == 409)) { }
        if (wasSaved) items.RemoveAll(x => x.Id == id);
        else
        {
            try { loading = Task.FromResult(await LoadAsync()); }
            catch (ApiException) { loading = null; } // The save succeeded; refresh the cache on the next read.
        }
        Changed?.Invoke(id, !wasSaved);
        return !wasSaved;
    }
}
