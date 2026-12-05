using System.Net.Http.Json;
using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Client.Services;
public sealed class BrowserMarketClient(HttpClient http) : IMarketClient
{
    public async Task<MarketOverviewDto> GetOverviewAsync()
    {
        using var response = await http.GetAsync("client-api/market");
        if (!response.IsSuccessStatusCode) throw new HttpRequestException("Markedsoversikten kunne ikke hentes.");
        return await response.Content.ReadFromJsonAsync<MarketOverviewDto>() ?? throw new HttpRequestException("Tomt svar fra tjenesten.");
    }
}
