using System.ComponentModel.DataAnnotations;
using Bruktborsen.Contracts;
namespace Bruktborsen.Web.Models;
public sealed class BidModel
{
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Skriv et bud mellom 0,01 og 999 999 999 kroner.")]
    public decimal Amount { get; set; }
}
public sealed class CategoryNameModel
{
    [Required(ErrorMessage = "Skriv et kategorinavn.")]
    [StringLength(50, ErrorMessage = "Navnet kan ha maks 50 tegn.")]
    public string Name { get; set; } = "";
}
public sealed class ReceivedOfferGroup
{
    public int ListingId { get; set; }
    public string Title { get; set; } = "";
    public ListingStatus Status { get; set; }
    public List<OfferDto> Offers { get; set; } = [];
}
