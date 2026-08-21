using Microsoft.AspNetCore.Mvc;
using MtgCollectionApi.Scryfall;

namespace MtgCollectionApi.Controllers;

[ApiController]
[Route("api/cards")]
public class CardsController(ScryfallClient scryfallClient) : ControllerBase
{
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<ScryfallCard>>> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("Query parameter 'q' is required.");
        }

        var cards = await scryfallClient.SearchByNameAsync(q, cancellationToken);
        return Ok(cards);
    }

    [HttpGet("named")]
    public async Task<ActionResult<ScryfallCard>> GetByExactName([FromQuery] string exact, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(exact))
        {
            return BadRequest("Query parameter 'exact' is required.");
        }

        var card = await scryfallClient.GetByExactNameAsync(exact, cancellationToken);
        return card is null ? NotFound() : Ok(card);
    }
}
