using Bruktborsen.Contracts;
using Bruktborsen.Web.Components;
using Bruktborsen.Web.Client.Pages;
using Bruktborsen.Web.Endpoints;
using Bruktborsen.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents().AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, SessionAuthenticationStateProvider>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/logg-inn";
    options.AccessDeniedPath = "/ingen-tilgang";
    options.Cookie.Name = "Bruktborsen.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = false;
    options.Events.OnValidatePrincipal = async context =>
    {
        if (context.Principal is not null && !context.HttpContext.RequestServices.GetRequiredService<ApiSessions>().IsActive(context.Principal))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
    };
});
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ApiSessions>();
builder.Services.AddScoped<ApiGateway>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<MarketplaceService>();
builder.Services.AddScoped<FavoriteState>();
builder.Services.AddScoped<IListingEditorClient, ListingEditorService>();
builder.Services.AddScoped<IMarketClient, MarketClient>();
builder.Services.AddOptions<ApiOptions>().Bind(builder.Configuration.GetSection(ApiOptions.SectionName))
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out var uri) && (uri.Scheme == "https" || uri.Scheme == "http"), "Api:BaseUrl må være en absolutt HTTP(S)-adresse.")
    .ValidateOnStart();
builder.Services.AddHttpClient("Api", (services, client) =>
{
    client.BaseAddress = new Uri(services.GetRequiredService<IOptions<ApiOptions>>().Value.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false });
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/feil", createScopeForErrors: true); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true) context.Response.Headers.CacheControl = "no-store";
    await next();
});
app.UseAntiforgery();
app.MapStaticAssets();
app.MapAccountEndpoints();
app.MapClientEndpoints();
app.MapListingEditorEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Market).Assembly);
app.Run();
