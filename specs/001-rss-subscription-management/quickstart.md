# Quickstart: RSS Subscription Management

## Prerequisites

- .NET 10 SDK installed. The current development host reports SDK 11.0.100 only; install the .NET 10 SDK before building this plan's `net10.0` projects.
- A supported browser and `curl` for API smoke checks.
- The backend and frontend projects created at the paths below by the implementation phase.

## Build and Test

From the repository root:

```sh
dotnet build backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet build frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet test tests/RSSFeedReader.Tests/RSSFeedReader.Tests.csproj
```

Expected result: both projects build and the focused API test suite passes.

## Run the End-to-End Workflow

Start the backend in one terminal:

```sh
dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
```

Confirm it listens at `http://localhost:5151`.

Start the frontend in a second terminal:

```sh
dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Open `http://localhost:5213` (or the URL reported by the frontend host if its launch profile differs). Confirm the subscription view shows an empty state.

Enter a non-empty feed URL, such as `https://devblogs.microsoft.com/dotnet/feed/`, and submit it. Confirm the full submitted value appears immediately and no feed content is fetched.

## API Smoke Checks

Add a subscription:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":"https://devblogs.microsoft.com/dotnet/feed/"}'
```

Expected result: `201 Created` with the submitted URL in the response body.

List subscriptions:

```sh
curl -i http://localhost:5151/api/subscriptions
```

Expected result: `200 OK` with a JSON array containing the submitted URL.

Submit an empty or whitespace-only value and confirm the API rejects it with `400 Bad Request` and adds no list entry.

## Configuration and Security Checks

- Confirm `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` points to `http://localhost:5151/api/`.
- Confirm the backend CORS policy allows the actual frontend origin, including `http://localhost:5213` for the documented local profile.
- In browser developer tools, confirm the frontend communicates with the local subscriptions API and makes no requests to submitted feed hosts.
- Restart the backend and confirm the subscription list is empty, as MVP state is in memory only.
