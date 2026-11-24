using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly object _sync = new();
    private readonly List<Subscription> _subscriptions = [];

    public Subscription[] GetAll()
    {
        lock (_sync)
        {
            return [.. _subscriptions];
        }
    }

    public Subscription Add(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("A subscription URL is required.", nameof(url));
        }

        var subscription = new Subscription(url);
        lock (_sync)
        {
            _subscriptions.Add(subscription);
        }

        return subscription;
    }
}