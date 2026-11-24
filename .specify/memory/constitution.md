<!--
Sync Impact Report
Version change: unratified scaffold -> 1.0.0
Modified principles: none; all five principles established
Added sections: Additional Constraints; Development Workflow and Quality Gates
Removed sections: none
Follow-up TODOs: none
-->
# RSSFeedReader Constitution

## Core Principles

### I. Secure by Design
Treat subscription URLs and all future feed content as untrusted input. The MVP stores and displays URLs only; it MUST NOT fetch or parse feeds. When feed fetching is approved, restrict requests to supported HTTP(S) schemes, apply timeouts and bounded response sizes, handle redirects safely, and never render feed HTML without sanitization. Keep secrets out of source control, grant only the access required, and configure API CORS for the intended frontend origins.

### II. Maintainable, Separated Responsibilities
Keep the ASP.NET Core Web API responsible for subscription operations and backend state, and keep Blazor WebAssembly responsible for user interaction and display. Place behavior in clear, focused units with explicit contracts. Read the API base URL from configuration. Add dependencies or abstractions only when required by an approved feature, and keep code straightforward to build on Windows, macOS, and Linux.

### III. MVP Scope and Incremental Delivery
Implement only the currently approved phase. The MVP supports adding a subscription URL and displaying the in-memory subscription list; it does not include feed fetching, persistence, removal, or background polling. Defer later-phase capabilities until separately approved, and avoid infrastructure or abstractions that exist only for hypothetical features. Keep the architecture capable of incremental extension without building those features early.

### IV. Verifiable Behavior and Code Quality
For each change, define observable acceptance criteria and add or update automated tests for the behavior and contracts affected. Keep code readable, use consistent naming and formatting, handle errors at the boundary that can act on them, and avoid duplicated logic. Before considering a change complete, run the relevant tests and builds for the touched projects; investigate failures introduced by the change.

### V. Clear, Reliable User Workflows
Adding a URL MUST update the visible subscription list immediately. Keep the MVP interface focused on subscription entry and the list. For local verification, confirm that the backend and frontend start, the configured API URL matches the backend address, CORS permits the frontend origin, and the browser reports no API connection errors. Extended-MVP refresh and item-display behavior requires visible success or failure feedback.

## Additional Constraints

- Use ASP.NET Core Web API for backend operations and Blazor WebAssembly for the frontend unless an approved plan changes the stack.
- Keep MVP subscription state in memory and accept user-provided URLs without feed validation, as specified by the project scope.
- Keep feed parsing, database persistence, subscription removal, scheduled polling, HTML content rendering, and other post-MVP capabilities out of the MVP.
- When feed fetching is approved, use `System.ServiceModel.Syndication` for basic RSS/Atom parsing and manual refresh; render plain text unless a separately reviewed sanitization approach is in place.

## Development Workflow and Quality Gates

1. Confirm that the proposed change belongs to the active MVP phase and identify its acceptance criteria.
2. Keep implementation changes within the frontend or backend responsibility, updating API contracts deliberately when needed.
3. Add focused tests for changed behavior; add integration coverage when API-to-frontend communication or shared contracts change.
4. Build and test the affected projects. For local end-to-end checks, verify backend and frontend startup, API base URL, CORS origin, and browser connectivity.
5. Review the change for untrusted input handling, accidental scope growth, configuration mistakes, and unnecessary complexity before completion.

## Governance

This constitution governs project implementation and review. Amend it when project goals, approved scope, technology, or quality requirements change; record the reason and update the version and amendment date in the same change. Use semantic versioning: MAJOR for incompatible governance changes, MINOR for new principles or material expansions, and PATCH for clarifications that do not change obligations. Review each proposed change for consistency with the stakeholder documents and verify that implementation and tests comply with these principles. Document and justify any approved exception in the change that introduces it.

**Version**: 1.0.0 | **Ratified**: 2026-11-23 | **Last Amended**: 2026-11-23
