using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MtgCollectionApi.Collection;
using MtgCollectionApi.Data;
using MtgCollectionApi.Scryfall;

namespace MtgCollectionApi.Controllers;

[Authorize]
[ApiController]
[Route("api/collection")]
public class CollectionController(AppDbContext db, ScryfallClient scryfallClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CollectionCardResponse>>> GetCollection(CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        // Inlined (not the ToResponse helper below) so EF Core can translate the
        // projection into SQL instead of pulling full entities into memory first.
        var cards = await db.CollectionCards
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.AddedAtUtc)
            .Select(c => new CollectionCardResponse(
                c.Id, c.ScryfallCardId, c.Name, c.ManaCost, c.TypeLine, c.OracleText,
                c.Power, c.Toughness, c.ImageUrl, c.BackImageUrl, c.AddedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(cards);
    }

    [HttpPost]
    public async Task<ActionResult<CollectionCardResponse>> AddCard(AddCardRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var alreadySaved = await db.CollectionCards
            .AnyAsync(c => c.UserId == userId && c.ScryfallCardId == request.ScryfallCardId, cancellationToken);
        if (alreadySaved)
        {
            return Conflict("This card is already in your collection.");
        }

        var scryfallCard = await scryfallClient.GetByIdAsync(request.ScryfallCardId, cancellationToken);
        if (scryfallCard is null)
        {
            return NotFound("No Scryfall card found with that id.");
        }

        var (imageUrl, backImageUrl) = ExtractImages(scryfallCard);

        var entry = new CollectionCard
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ScryfallCardId = scryfallCard.Id,
            Name = scryfallCard.Name,
            ManaCost = scryfallCard.ManaCost,
            TypeLine = scryfallCard.TypeLine,
            OracleText = scryfallCard.OracleText,
            Power = scryfallCard.Power,
            Toughness = scryfallCard.Toughness,
            ImageUrl = imageUrl,
            BackImageUrl = backImageUrl,
            AddedAtUtc = DateTime.UtcNow,
        };

        db.CollectionCards.Add(entry);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(StatusCodes.Status201Created, ToResponse(entry));
    }

    private Guid GetUserId()
    {
        var sub = User.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value;
        return Guid.Parse(sub);
    }

    private static (string? ImageUrl, string? BackImageUrl) ExtractImages(ScryfallCard card)
    {
        if (card.ImageUris is not null && card.ImageUris.TryGetValue("normal", out var url))
        {
            return (url, null);
        }

        if (card.CardFaces is { Count: > 0 } faces)
        {
            var front = faces[0].ImageUris?.GetValueOrDefault("normal");
            var back = faces.Count >= 2 ? faces[1].ImageUris?.GetValueOrDefault("normal") : null;
            return (front, back);
        }

        return (null, null);
    }

    private static CollectionCardResponse ToResponse(CollectionCard c) => new(
        c.Id, c.ScryfallCardId, c.Name, c.ManaCost, c.TypeLine, c.OracleText,
        c.Power, c.Toughness, c.ImageUrl, c.BackImageUrl, c.AddedAtUtc);
}
