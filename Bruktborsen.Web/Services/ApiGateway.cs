using System.Net.Http.Headers;
using System.Security.Claims;
using System.Net.Http.Json;
namespace Bruktborsen.Web.Services;
public sealed class ApiGateway(IHttpClientFactory clients, ApiSessions sessions)
{
    public async Task<T> GetAsync<T>(string path, ClaimsPrincipal? user = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (user is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await sessions.GetTokenAsync(user));
        try
        {
            using var response = await clients.CreateClient("Api").SendAsync(request);
            if (!response.IsSuccessStatusCode)
                throw new ApiException(response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    ? "Innloggingen er utløpt. Logg inn på nytt."
                    : "Opplysningene kunne ikke hentes. Prøv igjen.", (int)response.StatusCode);
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new ApiException("API-et returnerte et tomt svar.");
        }
        catch (HttpRequestException) { throw new ApiException("Vi får ikke kontakt med tjenesten. Prøv igjen senere."); }
        catch (TaskCanceledException) { throw new ApiException("Tjenesten brukte for lang tid. Prøv igjen."); }
    }
}
