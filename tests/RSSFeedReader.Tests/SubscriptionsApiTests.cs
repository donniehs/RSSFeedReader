using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public sealed class SubscriptionsApiTests
{
    [Fact]
    public async Task Get_returns_empty_list_at_start()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var subscriptions = await response.Content.ReadFromJsonAsync<SubscriptionDto[]>();
        Assert.NotNull(subscriptions);
        Assert.Empty(subscriptions);
    }

    [Fact]
    public async Task Post_adds_values_and_preserves_duplicate_entries()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        foreach (var url in new[] { "not-a-validated-url", "not-a-validated-url" })
        {
            var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        var subscriptions = await client.GetFromJsonAsync<SubscriptionDto[]>("/api/subscriptions");

        Assert.Equal(2, subscriptions?.Length);
        Assert.All(subscriptions!, subscription => Assert.Equal("not-a-validated-url", subscription.Url));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Post_rejects_empty_or_whitespace_values(string url)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/subscriptions", new { url });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var subscriptions = await client.GetFromJsonAsync<SubscriptionDto[]>("/api/subscriptions");
        Assert.Empty(subscriptions!);
    }

    private sealed record SubscriptionDto(string Url);
}
