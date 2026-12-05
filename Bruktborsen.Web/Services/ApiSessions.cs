using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.Extensions.Caching.Memory;
namespace Bruktborsen.Web.Services;

// Tokens holdes på serveren. Nettleseren får bare en beskyttet cookie med økt-ID.
public sealed class ApiSessions(IMemoryCache cache, IHttpClientFactory clients)
{
    public const string Claim = "bruktborsen_session";
    public string Create(TokenResponse tokens)
    {
        var id = Guid.NewGuid().ToString("N");
        cache.Set(id, new Session(tokens), TimeSpan.FromHours(8));
        return id;
    }
    public bool IsActive(ClaimsPrincipal user) => user.FindFirstValue(Claim) is string id && cache.TryGetValue<Session>(id, out _);
    public void Remove(ClaimsPrincipal user)
    {
        if (user.FindFirstValue(Claim) is string id) cache.Remove(id);
    }
    public async Task<string> GetTokenAsync(ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(Claim);
        if (id is null || !cache.TryGetValue<Session>(id, out var session) || session is null)
            throw new ApiException("Innloggingen er utløpt. Logg inn på nytt.", 401);
        await session.Gate.WaitAsync();
        try
        {
            if (session.Expires > DateTimeOffset.UtcNow.AddSeconds(30)) return session.Tokens.AccessToken;
            using var response = await clients.CreateClient("Api").PostAsJsonAsync("api/auth/refresh", new { refreshToken = session.Tokens.RefreshToken });
            if (!response.IsSuccessStatusCode)
            {
                cache.Remove(id);
                throw new ApiException("Innloggingen er utløpt. Logg inn på nytt.", 401);
            }
            session.Tokens = await response.Content.ReadFromJsonAsync<TokenResponse>()
                ?? throw new ApiException("Innloggingen kunne ikke fornyes.", 401);
            session.Expires = DateTimeOffset.UtcNow.AddSeconds(session.Tokens.ExpiresIn);
            return session.Tokens.AccessToken;
        }
        catch (HttpRequestException) { throw new ApiException("Vi får ikke kontakt med tjenesten."); }
        catch (TaskCanceledException) { throw new ApiException("Tjenesten brukte for lang tid."); }
        finally { session.Gate.Release(); }
    }
    private sealed class Session(TokenResponse tokens)
    {
        public TokenResponse Tokens { get; set; } = tokens;
        public DateTimeOffset Expires { get; set; } = DateTimeOffset.UtcNow.AddSeconds(tokens.ExpiresIn);
        public SemaphoreSlim Gate { get; } = new(1, 1);
    }
}
public sealed record TokenResponse(string AccessToken, int ExpiresIn, string RefreshToken);
