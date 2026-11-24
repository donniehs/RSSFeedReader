# Tasks: RSS Subscription Management

**Input**: Design documents from `specs/001-rss-subscription-management/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/subscriptions.openapi.yaml`, `quickstart.md`

**Tests**: Focused API and UI tests are included because the project constitution requires automated coverage for changed behavior and contracts. Run the tests before implementing the corresponding behavior and confirm they fail for the expected missing behavior.

## Phase 1: Setup

**Purpose**: Initialize the .NET solution and projects described in the implementation plan.

- [X] T001 Create `RSSFeedReader.sln` and the .NET 10 projects at `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`, `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`, and `tests/RSSFeedReader.Tests/RSSFeedReader.Tests.csproj`.
- [X] T002 Configure `net10.0`, solution membership, backend and frontend project references, and xUnit, `Microsoft.AspNetCore.Mvc.Testing`, and bUnit test dependencies in `RSSFeedReader.sln`, `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`, `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`, and `tests/RSSFeedReader.Tests/RSSFeedReader.Tests.csproj`.

---

## Phase 2: Foundational

**Purpose**: Establish local backend/frontend connectivity and remove template routing conflicts before story implementation.

- [X] T003 [P] Configure the backend local port and frontend-origin CORS policy in `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `backend/RSSFeedReader.Api/Program.cs`.
- [X] T004 [P] Configure the frontend local port and API base URL in `frontend/RSSFeedReader.UI/Properties/launchSettings.json` and `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`.
- [X] T005 [P] Remove the template `Home.razor`, `Counter.razor`, and `Weather.razor` pages and update navigation/layout in `frontend/RSSFeedReader.UI/Pages/Home.razor`, `frontend/RSSFeedReader.UI/Pages/Counter.razor`, `frontend/RSSFeedReader.UI/Pages/Weather.razor`, `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, and `frontend/RSSFeedReader.UI/Layout/MainLayout.razor`; verify no template root route remains before creating the subscription page in T011.

**Checkpoint**: Backend and frontend projects have matching local configuration, and the UI has no template route conflicts.

---

## Phase 3: User Story 1 - Add and View Subscriptions (Priority: P1)

**Goal**: Let the local user add a non-empty feed URL and see it in the subscription list immediately.

**Independent Test**: Start the backend and frontend, confirm the empty state, add two non-empty URL values, and verify both full values appear without a manual refresh or requests to feed hosts. Confirm blank submissions do not add entries.

### Tests for User Story 1

- [X] T006 [P] [US1] Write and run API integration tests for an initially empty list, adding and listing entries, repeated values, and rejection of empty or whitespace-only values in `tests/RSSFeedReader.Tests/SubscriptionsApiTests.cs`; verify the tests fail for the expected missing API behavior.
- [X] T007 [P] [US1] Write and run bUnit tests for the empty state and immediate display of the submitted full URL in `tests/RSSFeedReader.Tests/SubscriptionsPageTests.cs`; verify the tests fail for the expected missing UI behavior.

### Implementation for User Story 1

- [X] T008 [US1] Create the URL-only `Subscription` model and process-local append/list store in `backend/RSSFeedReader.Api/Models/Subscription.cs` and `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`, using `data-model.md` `Subscription.url` as the canonical field and validation definition.
- [X] T009 [US1] Implement `GET /api/subscriptions` and `POST /api/subscriptions` with the response and blank-input behavior in `specs/001-rss-subscription-management/contracts/subscriptions.openapi.yaml` in `backend/RSSFeedReader.Api/Program.cs`.
- [X] T010 [US1] Implement the configured subscriptions API client in `frontend/RSSFeedReader.UI/Services/SubscriptionClient.cs` using the API base URL from `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`.
- [X] T011 [US1] Implement the root subscription page with URL entry, blank-input prevention, empty state, immediate list update, and full URL display in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: User Story 1 works independently; the API tests and UI component tests pass.

---

## Phase 4: Polish and Cross-Cutting Validation

**Purpose**: Verify the complete MVP workflow and keep the run guide aligned with the implementation.

- [X] T012 Run the build, automated tests, backend/frontend startup, API base URL, CORS, browser connectivity, and no-feed-fetch checks from `specs/001-rss-subscription-management/quickstart.md`; update that guide if actual project launch profiles differ.

---

## Dependencies and Execution Order

### Phase Dependencies

- **Phase 1 Setup**: No dependencies; initialize the solution and projects first.
- **Phase 2 Foundational**: Depends on T001 and T002; blocks user story work until local configuration and routing are ready.
- **Phase 3 User Story 1**: Depends on Phase 2. Run T006 and T007 before implementation, then complete T008 through T011 in dependency order.
- **Phase 4 Polish**: Depends on the user story implementation and tests.

### User Story Dependencies

- **US1 (P1)**: Starts after Phase 2; no dependencies on other user stories.

### Parallel Opportunities

- T003, T004, and T005 modify separate backend/frontend configuration and UI template files and can proceed in parallel after Phase 1.
- T006 and T007 use separate test files and can be authored in parallel after Phase 2.
- T008 through T011 are sequential because the API depends on the store, the API client depends on the API, and the UI page depends on the client.

## Parallel Example: User Story 1

```text
After Phase 2:
- T006: API integration tests in tests/RSSFeedReader.Tests/SubscriptionsApiTests.cs
- T007: UI component tests in tests/RSSFeedReader.Tests/SubscriptionsPageTests.cs

After both test tasks establish the expected failing behavior:
- T008 -> T009 -> T010 -> T011
```

## Implementation Strategy

### MVP First

1. Complete Phase 1 and Phase 2.
2. Implement only User Story 1 and its automated tests.
3. Run the independent story test and the quickstart checks.
4. Stop at the working add-and-list MVP; do not add feed fetching, persistence, removal, or polling.

### Incremental Delivery

The feature contains one user story, so the complete MVP is the P1 add-and-view workflow. Later feed retrieval and persistence require a separately approved feature and plan.
