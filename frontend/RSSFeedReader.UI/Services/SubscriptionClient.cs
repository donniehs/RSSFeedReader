using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed record Subscription(string Url);

public sealed class SubscriptionClient(HttpClient httpClient)
{
    public async Task<Subscription[]> GetAllAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<Subscription[]>("subscriptions", cancellationToken) ?? [];

    public async Task<Subscription> AddAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("subscriptions", new { url }, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Subscription>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The subscriptions API returned an empty response.");
    }
}
