namespace Bruktborsen.Contracts;
public interface IMarketClient
{
    Task<MarketOverviewDto> GetOverviewAsync();
}
