using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<SubscriptionStore>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5213", "https://localhost:7025")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapGet("/api/subscriptions", (SubscriptionStore store) =>
    Results.Ok(store.GetAll()));

app.MapPost("/api/subscriptions", (CreateSubscriptionRequest request, SubscriptionStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Url))
    {
        return (IResult)Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid subscription",
            detail: "A non-empty URL is required.");
    }

    var subscription = store.Add(request.Url);
    return Results.Created("/api/subscriptions", subscription);
});

app.Run();

public sealed record CreateSubscriptionRequest(string Url);

public partial class Program;
