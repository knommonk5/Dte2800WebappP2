using Bruktborsen.Contracts;
using Bruktborsen.Web.Services;
namespace Bruktborsen.Web.Endpoints;
public static class ClientEndpoints
{
    public static void MapClientEndpoints(this WebApplication app)
    {
        app.MapGet("/client-api/market", async (IMarketClient market, HttpContext context) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            try { return Results.Ok(await market.GetOverviewAsync()); }
            catch (HttpRequestException) { return Results.Problem("Markedsoversikten kunne ikke hentes.", statusCode: 503); }
        });
    }
}
