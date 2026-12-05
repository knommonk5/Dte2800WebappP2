using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Bruktborsen.Contracts;
using Bruktborsen.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
namespace Bruktborsen.Web.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/konto/logg-inn", async (HttpContext context, IAntiforgery antiforgery, IHttpClientFactory clients, ApiSessions sessions) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context))
                return Results.BadRequest("Skjemaet er utløpt. Last siden på nytt og prøv igjen.");
            var form = await context.Request.ReadFormAsync();
            var returnUrl = LocalReturnUrl(form["returnUrl"].ToString());
            try
            {
                using var response = await clients.CreateClient("Api").PostAsJsonAsync("api/auth/login?useCookies=false&useSessionCookies=false",
                    new { email = form["email"].ToString(), password = form["password"].ToString() });
                if (!response.IsSuccessStatusCode)
                    return LoginError("E-post eller passord er feil, eller kontoen kan ikke brukes akkurat nå.", returnUrl);
                var tokens = await response.Content.ReadFromJsonAsync<TokenResponse>();
                if (tokens is null) return LoginError("Innloggingen kunne ikke fullføres.", returnUrl);
                using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
                using var meResponse = await clients.CreateClient("Api").SendAsync(request);
                if (!meResponse.IsSuccessStatusCode) return LoginError("Brukeropplysningene kunne ikke hentes.", returnUrl);
                var user = await meResponse.Content.ReadFromJsonAsync<UserDto>();
                if (user is null) return LoginError("Brukeropplysningene kunne ikke hentes.", returnUrl);
                sessions.Remove(context.User);
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Name, user.FullName),
                    new(ClaimTypes.Email, user.Email), new(ApiSessions.Claim, sessions.Create(tokens))
                };
                claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                    new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });
                return Results.LocalRedirect(returnUrl);
            }
            catch (HttpRequestException) { return LoginError("Vi får ikke kontakt med tjenesten. Prøv igjen senere.", returnUrl); }
            catch (TaskCanceledException) { return LoginError("Tjenesten brukte for lang tid. Prøv igjen.", returnUrl); }
        });
        app.MapPost("/konto/registrer", async (HttpContext context, IAntiforgery antiforgery, IHttpClientFactory clients) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context))
                return Results.BadRequest("Skjemaet er utløpt. Last siden på nytt og prøv igjen.");
            var form = await context.Request.ReadFormAsync();
            if (form["password"].ToString() != form["confirmPassword"].ToString())
                return RegisterError("Passordene er ikke like.");
            try
            {
                using var response = await clients.CreateClient("Api").PostAsJsonAsync("api/auth/register",
                    new { email = form["email"].ToString(), password = form["password"].ToString(), fullName = form["fullName"].ToString() });
                if (response.IsSuccessStatusCode) return Results.LocalRedirect("/logg-inn?registered=true");
                return RegisterError(await RegistrationErrorAsync(response));
            }
            catch (HttpRequestException) { return RegisterError("Vi får ikke kontakt med tjenesten. Prøv igjen senere."); }
            catch (TaskCanceledException) { return RegisterError("Tjenesten brukte for lang tid. Prøv igjen."); }
        });
        app.MapPost("/konto/logg-ut", async (HttpContext context, IAntiforgery antiforgery, ApiSessions sessions) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context))
                return Results.BadRequest("Skjemaet er utløpt. Last siden på nytt og prøv igjen.");
            sessions.Remove(context.User);
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.LocalRedirect("/");
        });
    }
    public static string LocalReturnUrl(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\')
        && !value.Any(char.IsControl) ? value : "/min-side";
    private static IResult LoginError(string message, string returnUrl) => Results.LocalRedirect("/logg-inn?error=" + Uri.EscapeDataString(message) + "&returnUrl=" + Uri.EscapeDataString(returnUrl));
    private static IResult RegisterError(string message) => Results.LocalRedirect("/registrer?error=" + Uri.EscapeDataString(message));
    private static async Task<string> RegistrationErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode != HttpStatusCode.BadRequest) return "Registrering kunne ikke fullføres. Prøv igjen.";
        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (!json.RootElement.TryGetProperty("errors", out var errors)) return "Kontroller navn, e-post og passord.";
            var codes = errors.EnumerateObject().Select(x => x.Name).ToArray();
            if (codes.Any(x => x.StartsWith("Password"))) return "Passordet må ha minst seks tegn, stor og liten bokstav, tall og spesialtegn.";
            if (codes.Contains("InvalidFullName")) return "Oppgi fullt navn med maksimalt 150 tegn.";
            return "Kontroller e-postadressen, eller prøv å logge inn hvis kontoen finnes fra før.";
        }
        catch (JsonException) { return "Kontroller navn, e-post og passord."; }
    }
}
