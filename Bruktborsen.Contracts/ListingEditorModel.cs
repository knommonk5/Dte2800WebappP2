using System.ComponentModel.DataAnnotations;
namespace Bruktborsen.Contracts;
public sealed class ListingEditorModel
{
    [Required(ErrorMessage = "Skriv en tittel.")]
    [StringLength(100, ErrorMessage = "Tittelen kan ha maks 100 tegn.")]
    public string Title { get; set; } = "";
    [StringLength(2000, ErrorMessage = "Beskrivelsen kan ha maks 2000 tegn.")]
    public string Description { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Prisen må være et positivt heltall.")]
    public int Price { get; set; }
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Opprinnelig pris må være mellom 0 og 999 999 999.")]
    public decimal OriginalPrice { get; set; }
    [Required(ErrorMessage = "Velg tilstand.")]
    [EnumDataType(typeof(Condition), ErrorMessage = "Velg en gyldig tilstand.")]
    public Condition? Condition { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Velg kategori.")]
    public int CategoryId { get; set; }
}
public sealed class PriceSuggestionDto
{
    public int CategoryId { get; set; }
    public Condition Condition { get; set; }
    public int SampleSize { get; set; }
    public bool HasSufficientData { get; set; }
    public decimal? SuggestedPrice { get; set; }
    public decimal? MedianNormalizedPrice { get; set; }
    public string? Message { get; set; }
}
public sealed class EditorData
{
    public List<CategoryDto> Categories { get; set; } = [];
    public ListingEditorModel Model { get; set; } = new();
    public PriceSuggestionDto? Suggestion { get; set; }
    public string? SuggestionError { get; set; }
}
public sealed class ListingClientException(string message) : Exception(message);
public interface IListingEditorClient
{
    Task<EditorData> LoadAsync(int? id);
    Task<PriceSuggestionDto> SuggestAsync(int categoryId, Condition condition);
    Task<int> SaveAsync(int? id, ListingEditorModel model);
}
public static class CategoryArtwork
{
    public static string Url(string? name) => name?.Trim().ToLowerInvariant() switch
    {
        "elektronikk" => "/images/categories/electronics.svg",
        "sykkel" => "/images/categories/bicycle.svg",
        "møbler" => "/images/categories/furniture.svg",
        "friluft" => "/images/categories/outdoors.svg",
        _ => "/images/categories/general.svg"
    };
    public static string ConditionName(Condition value) => value switch
    {
        Condition.New => "Ny", Condition.LikeNew => "Som ny", Condition.Good => "God stand",
        Condition.Used => "Brukt", Condition.Defect => "Defekt", _ => "Ukjent"
    };
}
