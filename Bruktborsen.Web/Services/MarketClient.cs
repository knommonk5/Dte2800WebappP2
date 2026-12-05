using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Services;
public sealed class MarketClient(ApiGateway api) : IMarketClient
{
    public async Task<MarketOverviewDto> GetOverviewAsync()
    {
        try { return await api.GetAsync<MarketOverviewDto>("api/analytics/overview"); }
        catch (ApiException ex) { throw new HttpRequestException(ex.Message, ex); }
    }
}
