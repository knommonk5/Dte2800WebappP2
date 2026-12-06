using Bruktborsen.Contracts;
using Microsoft.AspNetCore.Antiforgery;
namespace Bruktborsen.Web.Endpoints;
public static class ListingEditorEndpoints
{
    public static void MapListingEditorEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/client-api/listing-editor").RequireAuthorization();
        group.MapGet("/token", (HttpContext context, IAntiforgery antiforgery) =>
            Results.Ok(new { token = antiforgery.GetAndStoreTokens(context).RequestToken }));
        group.MapGet("/data", async (int? id, IListingEditorClient editor) =>
        {
            try { return Results.Ok(await editor.LoadAsync(id)); }
            catch (ListingClientException ex) { return Results.Problem(ex.Message, statusCode: 400); }
        });
        group.MapGet("/suggestion", async (int categoryId, Condition condition, IListingEditorClient editor) =>
        {
            if (categoryId <= 0 || !Enum.IsDefined(condition)) return Results.Problem("Velg kategori og tilstand.", statusCode: 400);
            try { return Results.Ok(await editor.SuggestAsync(categoryId, condition)); }
            catch (ListingClientException ex) { return Results.Problem(ex.Message, statusCode: 400); }
        });
        group.MapPost("/save", async (int? id, ListingEditorModel model, HttpContext context, IAntiforgery antiforgery, IListingEditorClient editor) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context)) return Results.Problem("Last siden på nytt før du lagrer.", statusCode: 400);
            try { return Results.Ok(await editor.SaveAsync(id, model)); }
            catch (ListingClientException ex) { return Results.Problem(ex.Message, statusCode: 400); }
        });
    }
}
