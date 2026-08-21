using Microsoft.EntityFrameworkCore;

namespace MtgCollectionApi.Data;

// Uniqueness is on (UserId, ScryfallCardId), not ScryfallCardId alone - it must be
// possible for two different users to save the same card.
[Index(nameof(UserId), nameof(ScryfallCardId), IsUnique = true)]
public class CollectionCard
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public required string ScryfallCardId { get; set; }
    public required string Name { get; set; }
    public string? ManaCost { get; set; }
    public string? TypeLine { get; set; }
    public string? OracleText { get; set; }
    public string? Power { get; set; }
    public string? Toughness { get; set; }
    public string? ImageUrl { get; set; }
    public string? BackImageUrl { get; set; }

    public DateTime AddedAtUtc { get; set; }
}
