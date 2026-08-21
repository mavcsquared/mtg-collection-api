using System.Net;
using System.Net.Http.Json;

namespace MtgCollectionApi.Scryfall;

public class ScryfallClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<ScryfallCard>> SearchByNameAsync(string query, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"cards/search?q={Uri.EscapeDataString(query)}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return [];
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ScryfallSearchResponse>(cancellationToken: cancellationToken);
        return result?.Data ?? [];
    }

    public async Task<ScryfallCard?> GetByExactNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"cards/named?exact={Uri.EscapeDataString(name)}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ScryfallCard>(cancellationToken: cancellationToken);
    }

    public async Task<ScryfallCard?> GetByIdAsync(string scryfallId, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"cards/{Uri.EscapeDataString(scryfallId)}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ScryfallCard>(cancellationToken: cancellationToken);
    }
}
