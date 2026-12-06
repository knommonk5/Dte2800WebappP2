using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
namespace Bruktborsen.Web.Services;
public sealed class ApiGateway(IHttpClientFactory clients, ApiSessions sessions)
{
    public async Task<T> GetAsync<T>(string path, ClaimsPrincipal? user = null)
    {
        using var response = await SendAsync(HttpMethod.Get, path, null, user);
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new ApiException("Tjenesten returnerte et tomt svar.");
    }
    public async Task<T> WriteAsync<T>(HttpMethod method, string path, object? body, ClaimsPrincipal user)
    {
        using var response = await SendAsync(method, path, body, user);
        // Some successful operations (including adding a favourite) have no response body.
        if (typeof(T) == typeof(object) || response.StatusCode == System.Net.HttpStatusCode.NoContent) return default!;
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new ApiException("Tjenesten returnerte et tomt svar. Kontroller oversikten.");
    }
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, ClaimsPrincipal? user)
    {
        using var request = new HttpRequestMessage(method, path);
        if (user is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await sessions.GetTokenAsync(user));
        if (body is not null) request.Content = JsonContent.Create(body);
        try
        {
            var response = await clients.CreateClient("Api").SendAsync(request);
            if (response.IsSuccessStatusCode) return response;
            using (response) { throw new ApiException(await ErrorAsync(response), (int)response.StatusCode); }
        }
        catch (HttpRequestException) { throw new ApiException("Vi får ikke kontakt med tjenesten. Prøv igjen senere."); }
        catch (TaskCanceledException) { throw new ApiException("Tjenesten brukte for lang tid. Kontroller oversikten før du prøver igjen."); }
    }
    private static async Task<string> ErrorAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        if (status == 401) return "Innloggingen er utløpt. Logg inn på nytt.";
        if (status == 403) return "Du har ikke tilgang til å utføre denne handlingen.";
        if (status is 400 or 404 or 409)
        {
            var text = await response.Content.ReadAsStringAsync();
            if (text.Length is > 0 and <= 2000)
            {
                try
                {
                    using var json = JsonDocument.Parse(text);
                    if (json.RootElement.ValueKind == JsonValueKind.String) return json.RootElement.GetString()!;
                    if (json.RootElement.ValueKind == JsonValueKind.Object && json.RootElement.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
                        return message.GetString()!;
                }
                catch (JsonException)
                {
                    if (response.Content.Headers.ContentType?.MediaType == "text/plain" && !text.Contains('<')) return text;
                }
            }
        }
        return status switch
        {
            400 => "Kontroller opplysningene og prøv igjen.",
            404 => "Opplysningene finnes ikke lenger. Oppdater oversikten.",
            409 => "Handlingen kan ikke utføres fordi opplysningene er endret. Oppdater oversikten og prøv igjen.",
            _ => "Handlingen kunne ikke fullføres. Prøv igjen senere."
        };
    }
}
