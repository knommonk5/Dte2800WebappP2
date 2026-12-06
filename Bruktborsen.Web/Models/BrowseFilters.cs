using Microsoft.AspNetCore.Http;
using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Models;
public sealed class BrowseFilters
{
    public const int PageSize = 12;
    public string Search { get; private set; } = "";
    public int? Category { get; private set; }
    public int? MinPrice { get; private set; }
    public int? MaxPrice { get; private set; }
    public Condition? Condition { get; private set; }
    public string Sort { get; private set; } = "newest";
    public int Page { get; private set; } = 1;
    public string? Error { get; private set; }
    public static BrowseFilters Parse(string? search, string? category, string? minPrice, string? maxPrice, string? condition, string? sort, string? page)
    {
        var result = new BrowseFilters { Search = search?.Trim() ?? "", Sort = string.IsNullOrWhiteSpace(sort) ? "newest" : sort.ToLowerInvariant() };
        if (result.Search.Length > 200) result.Error = "Søket kan ha maksimalt 200 tegn.";
        if (!string.IsNullOrWhiteSpace(category))
        {
            if (int.TryParse(category, out var value) && value > 0) result.Category = value;
            else result.Error = "Velg en gyldig kategori.";
        }
        if (!string.IsNullOrWhiteSpace(minPrice))
        {
            if (int.TryParse(minPrice, out var value) && value >= 0) result.MinPrice = value;
            else result.Error = "Minimumsprisen må være et positivt heltall eller null.";
        }
        if (!string.IsNullOrWhiteSpace(maxPrice))
        {
            if (int.TryParse(maxPrice, out var value) && value >= 0) result.MaxPrice = value;
            else result.Error = "Maksimumsprisen må være et positivt heltall eller null.";
        }
        if (result.MinPrice.HasValue && result.MaxPrice.HasValue && result.MinPrice > result.MaxPrice) result.Error = "Minimumsprisen kan ikke være høyere enn maksimumsprisen.";
        if (!string.IsNullOrWhiteSpace(condition))
        {
            if (Enum.TryParse<Condition>(condition, true, out var value) && Enum.IsDefined(value)) result.Condition = value;
            else result.Error = "Velg en gyldig tilstand.";
        }
        if (result.Sort is not ("newest" or "price_asc" or "price_desc")) result.Error = "Velg en gyldig sortering.";
        if (int.TryParse(page, out var requested) && requested > 0) result.Page = requested;
        return result;
    }
    public string ApiPath() => "api/listings" + QueryString.Create(Values(false, true));
    public string Url(int? page = null, int? category = null, bool changeCategory = false) => "/" + QueryString.Create(Values(true, false, page, category, changeCategory));
    private List<KeyValuePair<string, string?>> Values(bool includePage, bool api, int? page = null, int? category = null, bool changeCategory = false)
    {
        var values = new List<KeyValuePair<string, string?>>();
        if (!string.IsNullOrWhiteSpace(Search)) values.Add(new("search", Search));
        var categoryId = changeCategory ? category : Category;
        if (categoryId.HasValue) values.Add(new(api ? "categoryId" : "category", categoryId.Value.ToString()));
        if (MinPrice.HasValue) values.Add(new("minPrice", MinPrice.Value.ToString()));
        if (MaxPrice.HasValue) values.Add(new("maxPrice", MaxPrice.Value.ToString()));
        if (Condition.HasValue) values.Add(new("condition", ((int)Condition.Value).ToString()));
        values.Add(new("sort", Sort));
        if (includePage && (page ?? Page) > 1) values.Add(new("page", (page ?? Page).ToString()));
        return values;
    }
    public static string SafeReturnUrl(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Contains('\\') || value.Any(char.IsControl)) return "/";
        return value.Split('?', '#')[0] is "/" or "/annonser" or "/favoritter" ? value : "/";
    }
}
