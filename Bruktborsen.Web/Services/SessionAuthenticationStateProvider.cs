using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
namespace Bruktborsen.Web.Services;
public sealed class SessionAuthenticationStateProvider(ILoggerFactory loggerFactory, ApiSessions sessions)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    protected override TimeSpan RevalidationInterval => TimeSpan.FromMinutes(1);
    protected override Task<bool> ValidateAuthenticationStateAsync(AuthenticationState state, CancellationToken cancellationToken)
        => Task.FromResult(sessions.IsActive(state.User));
}
