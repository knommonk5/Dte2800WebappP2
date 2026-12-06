using System.Net.Http.Json;
using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Client.Services;
public sealed class BrowserListingEditorClient(HttpClient http) : IListingEditorClient
{
    public Task<EditorData> LoadAsync(int? id) => GetAsync<EditorData>("data" + (id is null ? "" : $"?id={id}"));
    public Task<PriceSuggestionDto> SuggestAsync(int categoryId, Condition condition) => GetAsync<PriceSuggestionDto>($"suggestion?categoryId={categoryId}&condition={(int)condition}");
    public async Task<int> SaveAsync(int? id, ListingEditorModel model)
    {
        try
        {
            var token = await GetAsync<TokenResponse>("token");
            using var request = new HttpRequestMessage(HttpMethod.Post, "client-api/listing-editor/save" + (id is null ? "" : $"?id={id}")) { Content = JsonContent.Create(model) };
            request.Headers.Add("RequestVerificationToken", token.Token);
            using var response = await http.SendAsync(request);
            return await ReadAsync<int>(response);
        }
        catch (HttpRequestException) { throw new ListingClientException("Tjenesten er utilgjengelig. Kontroller oversikten før du prøver igjen."); }
        catch (TaskCanceledException) { throw new ListingClientException("Forespørselen tok for lang tid. Kontroller oversikten før du prøver igjen."); }
    }
    private async Task<T> GetAsync<T>(string path)
    {
        try { using var response = await http.GetAsync("client-api/listing-editor/" + path); return await ReadAsync<T>(response); }
        catch (HttpRequestException) { throw new ListingClientException("Vi får ikke kontakt med tjenesten. Prøv igjen senere."); }
        catch (TaskCanceledException) { throw new ListingClientException("Tjenesten brukte for lang tid. Prøv igjen."); }
    }
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
            throw new ListingClientException("Logg inn på nytt for å fortsette.");
        if (!response.IsSuccessStatusCode)
        {
            string? detail = null;
            try { detail = (await response.Content.ReadFromJsonAsync<Problem>())?.Detail; } catch (System.Text.Json.JsonException) { }
            throw new ListingClientException(detail ?? "Handlingen kunne ikke fullføres. Prøv igjen.");
        }
        try { return (await response.Content.ReadFromJsonAsync<T>())!; }
        catch (System.Text.Json.JsonException) { throw new ListingClientException("Innloggingen kan ha utløpt. Logg inn på nytt."); }
    }
    private sealed class TokenResponse { public string Token { get; set; } = ""; }
    private sealed class Problem { public string? Detail { get; set; } }
}
