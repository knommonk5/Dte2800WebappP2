using System.Globalization;
using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Services;
public static class ListingPresentation
{
    private static readonly CultureInfo Norwegian = CultureInfo.GetCultureInfo("nb-NO");
    public static string Money(decimal price) => price.ToString("N0", Norwegian) + " kr";
    public static string ConditionName(Condition condition) => condition switch
    {
        Condition.New => "Ny", Condition.LikeNew => "Som ny", Condition.Good => "God stand", Condition.Used => "Brukt", Condition.Defect => "Defekt", _ => "Ikke oppgitt"
    };
    public static string Assessment(string? value) => value switch { "Low" => "Lav pris", "Normal" => "Normal pris", "High" => "Høy pris", _ => "For lite grunnlag" };
    public static string AssessmentClass(string? value) => value switch { "Low" => "assessment-low", "Normal" => "assessment-normal", "High" => "assessment-high", _ => "assessment-unknown" };
    public static string AssessmentDescription(string? value) => value switch
    {
        "Low" => "Prisen ligger lavt sammenlignet med tidligere salg i samme kategori, justert for tilstand.",
        "Normal" => "Prisen ligger innenfor det beregnede normalområdet for tidligere salg i samme kategori, justert for tilstand.",
        "High" => "Prisen ligger høyt sammenlignet med tidligere salg i samme kategori, justert for tilstand.",
        _ => "Det finnes for få gyldige salg i denne kategorien til å gi en prisvurdering."
    };
    public static string DetailUrl(int id, string returnUrl) => $"/annonser/{id}?returnUrl={Uri.EscapeDataString(returnUrl)}";
    public static bool HasImage(string? value) => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http";
    public static string OfferMoney(decimal value) => value.ToString("N2", Norwegian) + " kr";
    public static string OfferStatusName(OfferStatus value) => value switch
    {
        OfferStatus.Pending => "Venter på svar", OfferStatus.Accepted => "Akseptert", OfferStatus.Rejected => "Avslått", OfferStatus.Withdrawn => "Trukket tilbake", _ => "Ukjent"
    };
    public static IEnumerable<OfferDto> OrderOffers(IEnumerable<OfferDto> offers) => offers.OrderByDescending(x => x.Status == OfferStatus.Pending).ThenByDescending(x => x.CreatedDate);
}
