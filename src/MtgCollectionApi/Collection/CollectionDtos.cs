using System.ComponentModel.DataAnnotations;

namespace MtgCollectionApi.Collection;

public record AddCardRequest([Required] string ScryfallCardId);

public record CollectionCardResponse(
    Guid Id,
    string ScryfallCardId,
    string Name,
    string? ManaCost,
    string? TypeLine,
    string? OracleText,
    string? Power,
    string? Toughness,
    string? ImageUrl,
    string? BackImageUrl,
    DateTime AddedAtUtc
);
