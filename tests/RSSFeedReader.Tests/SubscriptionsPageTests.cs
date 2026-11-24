using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Services;

public sealed class SubscriptionsPageTests
{
    [Fact]
    public void Empty_list_shows_empty_state()
    {
        using var context = CreateContext();
        var pageType = GetSubscriptionsPageType();
        Assert.NotNull(pageType);

        var renderedPage = context.Render<DynamicComponent>(parameters =>
            parameters.Add(component => component.Type, pageType));

        Assert.Contains("No subscriptions yet", renderedPage.Markup);
    }

    [Fact]
    public void Adding_url_displays_full_value_immediately()
    {
        using var context = CreateContext();
        var pageType = GetSubscriptionsPageType();
        Assert.NotNull(pageType);
        var renderedPage = context.Render<DynamicComponent>(parameters =>
            parameters.Add(component => component.Type, pageType));
        const string url = "https://example.test/feed.xml";

        renderedPage.Find("input").Input(url);
        renderedPage.Find("button[type='submit']").Click();

        Assert.Contains(url, renderedPage.Markup);
    }

    private static BunitContext CreateContext()
    {
        var context = new BunitContext();
        var httpClient = new HttpClient(new SubscriptionsHandler())
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        };
        context.Services.AddSingleton(httpClient);

        context.Services.AddSingleton(new SubscriptionClient(httpClient));

        return context;
    }

    private static Type? GetSubscriptionsPageType() =>
        LoadUiAssembly().GetType("RSSFeedReader.UI.Pages.Subscriptions");

    private static Assembly LoadUiAssembly() => Assembly.Load("RSSFeedReader.UI");

    private sealed class SubscriptionsHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get)
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(Array.Empty<SubscriptionDto>())
                };
            }

            var subscription = await request.Content!.ReadFromJsonAsync<SubscriptionDto>(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = JsonContent.Create(subscription)
            };
        }
    }

    private sealed record SubscriptionDto(string Url);
}
