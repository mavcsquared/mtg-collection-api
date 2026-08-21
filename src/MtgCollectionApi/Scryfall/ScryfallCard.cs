using System.Text.Json.Serialization;

namespace MtgCollectionApi.Scryfall;

public record ScryfallCard(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("mana_cost")] string? ManaCost,
    [property: JsonPropertyName("type_line")] string? TypeLine,
    [property: JsonPropertyName("oracle_text")] string? OracleText,
    [property: JsonPropertyName("power")] string? Power,
    [property: JsonPropertyName("toughness")] string? Toughness,
    [property: JsonPropertyName("image_uris")] Dictionary<string, string>? ImageUris,
    [property: JsonPropertyName("card_faces")] List<ScryfallCardFace>? CardFaces,
    [property: JsonPropertyName("scryfall_uri")] string? ScryfallUri
);

public record ScryfallCardFace(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("image_uris")] Dictionary<string, string>? ImageUris
);

internal record ScryfallSearchResponse(
    [property: JsonPropertyName("data")] List<ScryfallCard> Data
);
