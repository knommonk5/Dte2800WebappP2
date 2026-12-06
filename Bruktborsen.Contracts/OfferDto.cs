namespace Bruktborsen.Contracts;
public enum OfferStatus { Pending, Accepted, Rejected, Withdrawn }
public sealed class OfferDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public OfferStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public int ListingId { get; set; }
    public string ListingTitle { get; set; } = "";
    public string BuyerId { get; set; } = "";
    public string BuyerName { get; set; } = "";
}
