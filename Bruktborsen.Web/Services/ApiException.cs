namespace Bruktborsen.Web.Services;
public sealed class ApiException(string message, int statusCode = 503) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
